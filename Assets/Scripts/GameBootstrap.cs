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

            // Duel Hall (floor, walls, 8 pillars, spawns).
            var hall = gameObject.AddComponent<DuelHallBuilder>();
            hall.Build();

            // Player + bot, both on the slimmed free Superhero base.
            var player = SpawnFighter("Player", hall.PlayerSpawn, true, Female);
            var bot = SpawnFighter("Bot", hall.BotSpawn, false, Female);

            var pc = player.GetComponent<PlayerController>();
            var bc = bot.GetComponent<BotController>();
            bc.Target = player.transform;

            // Camera: arm 3.40 m, FOV 58, aim lock always ON.
            var cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
            }
            var aimCam = cam.GetComponent<AimLockCamera>() ?? cam.gameObject.AddComponent<AimLockCamera>();
            aimCam.Target = player.transform;
            aimCam.Fov = GameConstants.CameraFov;

            // Light, so the hall is actually visible.
            var lightGo = new GameObject("Sun");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.ambientIntensity = 0.6f;

            // Touch controls.
            var ui = gameObject.AddComponent<TouchControlsUI>();
            ui.Player = pc;
            ui.MacroSequencer = macroSequencer;

            // HUD: HP + version, top-left, plain text (M1 — no overlap).
            var hud = gameObject.AddComponent<HudText>();
            hud.Player = pc;
            hud.Bot = bc;
        }

        private GameObject SpawnFighter(string name, Vector3 spawn, bool isPlayer, bool female)
        {
            var prefab = Resources.Load<GameObject>(female ? BaseFemale : BaseMale);
            if (prefab == null)
            {
                Debug.LogError("[Gunz] Base character not found: " + (female ? BaseFemale : BaseMale));
                return new GameObject(name);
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
            OutfitAssembler.Dress(anim, female
                ? OutfitAssembler.ClanWarMixFemale
                : OutfitAssembler.ClanWarMixMale);
            OutfitAssembler.AddHair(anim, female ? "Hair_Long" : "Hair_SimpleParted");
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
            var go = new GameObject("HUD");
            go.transform.SetParent(canvas != null ? canvas.transform : transform, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f); rt.anchorMax = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(20f, -20f);
            rt.sizeDelta = new Vector2(500f, 60f);
            text = go.AddComponent<UnityEngine.UI.Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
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
