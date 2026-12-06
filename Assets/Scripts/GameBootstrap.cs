// Gunz — fresh Unity restart, M1.
// Bootstrap: builds the Duel Hall, spawns the player (female, Clan War
// mix outfit, slimmed Superhero base) and 1 bot, wires the camera and
// the touch controls. Everything is built at runtime from Resources, so
// the scene file only needs this component + a camera + a light.
// M1 deliverable: 1 character, Duel Hall, movement + camera + touch +
// aim lock, 1 bot. Not a full game.
using UnityEngine;
using UnityEngine.UI;

namespace Gunz
{
    public class GameBootstrap : MonoBehaviour
    {
        public bool Female = true;
        public string BaseFemale = "Characters/Quaternius/Base/Superhero_Female_FullBody";
        public string BaseMale = "Characters/Quaternius/Base/Superhero_Male_FullBody";

        private MacroSequencer macroSequencer;

        void Start()
        {
            macroSequencer = new MacroSequencer();

            // v3 — order matters. Build #3 went black after the Lobby:
            // Start() used to spawn/dress the fighters FIRST and only
            // then create the light, camera and UI. Any exception while
            // spawning (bad model load, outfit rebind) aborted Start()
            // and left a black, unlit scene with no controls. Now the
            // light + camera + hall come first, and each fighter is
            // spawned inside its own try/catch with a visible capsule
            // fallback, so the game can never die black on this path.
            // Light, so the hall is actually visible.
            var lightGo = new GameObject("Sun");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.ambientIntensity = 0.6f;

            // Camera first: prefer the scene camera (tag it MainCamera —
            // the hand-written scenes left it Untagged, so Camera.main
            // was null), else create one.
            var cam = Camera.main;
            if (cam == null)
            {
                var sceneCam = Object.FindFirstObjectByType<Camera>();
                if (sceneCam != null)
                {
                    sceneCam.gameObject.tag = "MainCamera";
                    cam = sceneCam;
                }
                else
                {
                    var camGo = new GameObject("Main Camera");
                    camGo.tag = "MainCamera";
                    cam = camGo.AddComponent<Camera>();
                }
            }
            var aimCam = cam.GetComponent<AimLockCamera>() ?? cam.gameObject.AddComponent<AimLockCamera>();
            aimCam.Fov = GameConstants.CameraFov;

            // Duel Hall (floor, walls, 8 pillars, spawns).
            var hall = gameObject.AddComponent<DuelHallBuilder>();
            try { hall.Build(); }
            catch (System.Exception e)
            {
                Debug.LogError("[Gunz] DuelHall build failed: " + e);
            }

            // Player + bot, both on the slimmed free Superhero base.
            // Each spawn is guarded: a failed fighter becomes a visible
            // capsule WITH its controller, never a bare GameObject, so
            // the lines below can never NullReference.
            var player = SpawnFighterSafe("Player", hall.PlayerSpawn, true, Female);
            var bot = SpawnFighterSafe("Bot", hall.BotSpawn, false, Female);

            var pc = player.GetComponent<PlayerController>();
            var bc = bot.GetComponent<BotController>();
            if (bc != null) bc.Target = player.transform;

            // Camera: arm 3.40 m, FOV 58, aim lock always ON.
            aimCam.Target = player.transform;

            // Touch controls.
            var ui = gameObject.AddComponent<TouchControlsUI>();
            ui.Player = pc;
            ui.MacroSequencer = macroSequencer;

            // HUD: HP + version, top-left, plain text (M1 — no overlap).
            var hud = gameObject.AddComponent<HudText>();
            hud.Player = pc;
            hud.Bot = bc;
        }

        // Spawn with a visible fallback: never returns a fighter without
        // its controller, and never throws out of Start().
        private GameObject SpawnFighterSafe(string name, Vector3 spawn, bool isPlayer, bool female)
        {
            try { return SpawnFighter(name, spawn, isPlayer, female); }
            catch (System.Exception e)
            {
                Debug.LogError("[Gunz] Spawn failed for " + name + ": " + e);
            }
            var fallback = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            fallback.name = name;
            fallback.transform.position = spawn;
            var wrapper = new GameObject(name + "_Root");
            wrapper.transform.position = spawn;
            fallback.transform.SetParent(wrapper.transform, false);
            fallback.transform.localPosition = Vector3.up * 0.9f;
            var cc = wrapper.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            if (isPlayer) wrapper.AddComponent<PlayerController>();
            else wrapper.AddComponent<BotController>();
            return wrapper;
        }

        private GameObject SpawnFighter(string name, Vector3 spawn, bool isPlayer, bool female)
        {
            var prefab = Resources.Load<GameObject>(female ? BaseFemale : BaseMale);
            if (prefab == null)
            {
                Debug.LogError("[Gunz] Base character not found: " + (female ? BaseFemale : BaseMale));
                throw new System.InvalidOperationException("Base character not found: " + (female ? BaseFemale : BaseMale));
            }
            var go = Instantiate(prefab, spawn, Quaternion.identity);
            go.name = name;
            // The FBX root is the model itself — wrap it so the fighter
            // root (CharacterController) and the model root (Slimmer) differ.
            var wrapper = new GameObject(name + "_Root");
            wrapper.transform.position = spawn;
            go.transform.SetParent(wrapper.transform, false);
            go.transform.localPosition = Vector3.zero;
            var anim = go.GetComponent<Animator>() ?? go.AddComponent<Animator>();
            var slimmer = go.GetComponent<CharacterSlimmer>() ?? go.AddComponent<CharacterSlimmer>();
            slimmer.Apply();

            var cc = wrapper.AddComponent<CharacterController>();
            cc.height = slimmer.SlimmedHeight;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, slimmer.SlimmedHeight / 2f, 0f);

            if (isPlayer)
            {
                wrapper.AddComponent<PlayerController>();
                // Face the bot (north).
                wrapper.transform.rotation = Quaternion.LookRotation(Vector3.back);
            }
            else
            {
                wrapper.AddComponent<BotController>();
                wrapper.transform.rotation = Quaternion.LookRotation(Vector3.forward);
            }

            // Dress it: Clan War mix (Ranger + Peasant, free MCO).
            // Outfit failure must not kill the fighter: guard it.
            try
            {
                OutfitAssembler.Dress(anim, female
                    ? OutfitAssembler.ClanWarMixFemale
                    : OutfitAssembler.ClanWarMixMale);
                OutfitAssembler.AddHair(anim, female ? "Hair_Long" : "Hair_SimpleParted");
            }
            catch (System.Exception e)
            {
                Debug.LogError("[Gunz] Outfit failed for " + name + ": " + e);
            }
            return wrapper;
        }
    }

    // Minimal HUD: HP + version, top-left. Kept tiny so text cannot overlap.
    public class HudText : MonoBehaviour
    {
        public PlayerController Player;
        public BotController Bot;
        private UnityEngine.UI.Text text;

        void Start()
        {
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas == null)
            {
                // No canvas yet (TouchControlsUI Start may not have run):
                // make our own instead of parenting to a bare GameObject,
                // where the HUD would never render.
                var canvasGo = new GameObject("HUDCanvas");
                canvas = canvasGo.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasGo.AddComponent<GraphicRaycaster>();
            }
            var go = new GameObject("HUD");
            go.transform.SetParent(canvas.transform, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f); rt.anchorMax = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(20f, -20f);
            rt.sizeDelta = new Vector2(500f, 60f);
            text = go.AddComponent<UnityEngine.UI.Text>();
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font != null) text.font = font;
            text.fontSize = 28;
            text.color = Color.white;
            text.alignment = TextAnchor.UpperLeft;
        }

        void Update()
        {
            if (text == null) return;
            int php = Player != null ? Player.Hp : 0;
            int bhp = Bot != null ? Bot.Hp : 0;
            text.text = $"GUNZ M1  •  YOU {php} HP  •  BOT {bhp} HP";
        }
    }
}
