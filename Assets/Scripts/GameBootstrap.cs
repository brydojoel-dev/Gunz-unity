// Gunz — fresh Unity restart, M2.
// Bootstrap: builds the map (Duel Hall or Town), spawns the fighters,
// wires camera / touch / sound / match. Everything is built at runtime
// from Resources, so the scene file only needs this component + camera.
// M2: animations (ProceduralAnimator, no T-pose), Town map, Clan War
// 4v4 with map rotation, all 23 outfits in the Store, procedural sound.
// Modes: Duel = 4-player rotation, 1v1 bouts, winner stays. Clan War =
// 4v4, 4 rounds to win, map rotates DuelHall <-> Town every round.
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
        private MatchManager match;
        private GameObject mapRoot;
        private SoundBank sounds;

        void Start()
        {
            // DEBUG ONLY (Build #8-debug): on-screen spawn diagnostics.
            // Added FIRST, before any spawn, so the [Gunz] spawn log
            // lines are captured by the overlay instead of missed.
            // Delete this line + GunzDebugOverlay.cs before any release build.
            gameObject.AddComponent<GunzDebugOverlay>();

            macroSequencer = new MacroSequencer();
            sounds = gameObject.AddComponent<SoundBank>();
            GameMode.EquippedSetId = PlayerPrefs.GetString("gunz_equipped_set", "clan_war");

            // Light + camera FIRST (v3 lesson: a spawn exception must never
            // leave a black, unlit scene with no controls).
            var lightGo = new GameObject("Sun");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.ambientIntensity = 0.6f;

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

            // Map (rebuilt on Clan War rotation).
            mapRoot = new GameObject("MapRoot");
            BuildMap(GameMode.Map);

            // Fighters, by mode.
            match = gameObject.AddComponent<MatchManager>();
            match.Mode = GameMode.Mode;
            match.SetMap(GameMode.Map);
            match.OnRotateMap = RebuildMap;
            SpawnFighters();
            match.StartMatch();

            var pc = PlayerFighter();
            aimCam.Target = pc != null ? pc.transform : null;

            // Touch controls + macro runner.
            var ui = gameObject.AddComponent<TouchControlsUI>();
            ui.Player = pc;
            ui.MacroSequencer = macroSequencer;
            var runner = gameObject.AddComponent<MacroRunner>();
            runner.Player = pc;
            runner.Sequencer = macroSequencer;
            ui.MacroRunner = runner;

            // HUD: HP + mode + rounds.
            var hud = gameObject.AddComponent<HudText>();
            hud.Player = pc;
            hud.Match = match;
        }

        private PlayerController PlayerFighter()
        {
            foreach (var f in match.Fighters)
                if (f.IsPlayer) return f.Player;
            return null;
        }

        // --- map -------------------------------------------------------------
        private void BuildMap(MapKind map)
        {
            if (map == MapKind.Town)
            {
                var town = mapRoot.AddComponent<TownBuilder>();
                try { town.Build(); } catch (System.Exception e)
                { Debug.LogError("[Gunz] Town build failed: " + e); }
            }
            else
            {
                var hall = mapRoot.AddComponent<DuelHallBuilder>();
                try { hall.Build(); } catch (System.Exception e)
                { Debug.LogError("[Gunz] DuelHall build failed: " + e); }
            }
        }

        private void RebuildMap(MapKind map)
        {
            foreach (Transform child in mapRoot.transform) Object.Destroy(child.gameObject);
            BuildMap(map);
            // Fixed spawns after every rotation: team A south, team B north.
            var town = mapRoot.GetComponent<TownBuilder>();
            int a = 0, b = 0;
            foreach (var f in match.Fighters)
            {
                if (f.Team == 0)
                {
                    f.Spawn = town != null ? town.TeamASpawns[a % 4]
                        : new Vector3(-15f + a * 10f, 0f, 20f);
                    a++;
                }
                else
                {
                    f.Spawn = town != null ? town.TeamBSpawns[b % 4]
                        : new Vector3(-15f + b * 10f, 0f, -20f);
                    b++;
                }
            }
        }

        // --- fighters ----------------------------------------------------------
        private void SpawnFighters()
        {
            if (GameMode.Mode == MatchMode.ClanWar)
            {
                // 4v4: player + 3 allies (team 0) vs 4 enemies (team 1).
                SpawnOne("Player", TeamSpawn(0, 0), true, 0, true);
                for (int i = 0; i < 3; i++)
                    SpawnOne("Ally" + (i + 1), TeamSpawn(0, i + 1), false, 0, i % 2 == 0);
                for (int i = 0; i < 4; i++)
                    SpawnOne("Enemy" + (i + 1), TeamSpawn(1, i), false, 1, i % 2 != 0);
            }
            else
            {
                // Duel rotation: player + 3 bots, 1v1 bouts in line.
                SpawnOne("Player", DuelSpawn(0), true, 0, true);
                for (int i = 0; i < 3; i++)
                    SpawnOne("Bot" + (i + 1), DuelSpawn(i + 1), false, 1, i % 2 != 0);
            }
        }

        private Vector3 TeamSpawn(int team, int index)
        {
            var town = mapRoot.GetComponent<TownBuilder>();
            if (town != null)
                return team == 0 ? town.TeamASpawns[index % 4] : town.TeamBSpawns[index % 4];
            return team == 0
                ? new Vector3(-15f + index * 10f, 0f, 20f)
                : new Vector3(-15f + index * 10f, 0f, -20f);
        }

        private Vector3 DuelSpawn(int index)
        {
            var town = mapRoot.GetComponent<TownBuilder>();
            if (town != null)
                return index == 0 ? town.PlayerSpawn : town.BotSpawn + new Vector3((index - 1) * 8f - 8f, 0f, 0f);
            return index == 0 ? new Vector3(0f, 0f, 20f)
                : new Vector3((index - 1) * 10f - 10f, 0f, -20f);
        }

        private GameObject SpawnOne(string name, Vector3 spawn, bool isPlayer, int team, bool female)
        {
            var root = SpawnFighterSafe(name, spawn, isPlayer, female);
            var pc = root.GetComponent<PlayerController>();
            var bc = root.GetComponent<BotController>();
            if (bc != null)
            {
                bc.Team = team;
                bc.Match = match;
                if (isPlayer) bc.Target = root.transform;
            }
            if (pc != null) pc.Match = match;
            match.Register(root, team, isPlayer, name, spawn);
            return root;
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
            // v6 diagnostics: the base model DID load — say so, with the path.
            Debug.Log("[Gunz] Spawn " + name + ": base OK path=" + (female ? BaseFemale : BaseMale)
                + " female=" + female + " player=" + isPlayer);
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
            // v6: add FighterRig EXPLICITLY here, before ProceduralAnimator,
            // instead of relying on ProceduralAnimator.Awake to add it
            // implicitly (Build #7 audit note — if the rig was never added,
            // no bone lookup, no pose, no hair, and nothing said so).
            var rig = go.GetComponent<FighterRig>() ?? go.AddComponent<FighterRig>();
            rig.Setup();
            Debug.Log("[Gunz] Spawn " + name + ": bones " + rig.FoundBoneCount()
                + "/20 missing=" + rig.MissingBoneNames() + " rigReady=" + rig.Ready
                + " slimmedHeight=" + slimmer.SlimmedHeight);
            // M2: procedural animation on the MODEL (bones live under it).
            var proc = go.GetComponent<ProceduralAnimator>() ?? go.AddComponent<ProceduralAnimator>();
            proc.IsBot = !isPlayer;
            proc.OnFootstep = () => sounds?.PlayStep();
            // v6 diagnostics: animator present, enabled, and weapon props built?
            Debug.Log("[Gunz] Spawn " + name + ": proc=" + (proc != null)
                + " procEnabled=" + (proc != null && proc.enabled)
                + " sword=" + (FindDeep(go.transform, "GoldenSword") != null)
                + " gun=" + (FindDeep(go.transform, "BreakerShotgun") != null));

            var cc = wrapper.AddComponent<CharacterController>();
            cc.height = slimmer.SlimmedHeight;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, slimmer.SlimmedHeight / 2f, 0f);

            if (isPlayer)
            {
                var pc = wrapper.AddComponent<PlayerController>();
                pc.Animator = proc;
                pc.Sounds = sounds;
                wrapper.transform.rotation = Quaternion.LookRotation(Vector3.back);
            }
            else
            {
                var bc = wrapper.AddComponent<BotController>();
                bc.Animator = proc;
                bc.Sounds = sounds;
                wrapper.transform.rotation = Quaternion.LookRotation(Vector3.forward);
            }

            // Dress it: the player's equipped Store set; everyone else the
            // Clan War mix. Outfit failure must not kill the fighter.
            // v6: outfit and hair in SEPARATE try/catches (Build #7 audit
            // note — one ApplySet exception used to skip the hair too).
            try
            {
                var look = isPlayer
                    ? OutfitSets.Find(GameMode.EquippedSetId)
                    : OutfitSets.Find("clan_war");
                Debug.Log("[Gunz] Spawn " + name + ": dressing set=" + look.SetId);
                OutfitAssembler.ApplySet(anim, look, female);
            }
            catch (System.Exception e)
            {
                Debug.LogError("[Gunz] Outfit failed for " + name + ": " + e);
            }
            try
            {
                // Hair: Head bone lookup is by name now (Generic avatar
                // broke the old HumanBodyBones lookup — it never added hair).
                var head = rig != null ? rig.Head : null;
                if (head == null)
                {
                    Debug.LogWarning("[Gunz] Hair skipped for " + name + ": Head bone NULL");
                }
                else
                {
                    string hairName = female ? "Hair_Long" : "Hair_SimpleParted";
                    var hairPrefab = Resources.Load<GameObject>(
                        "Characters/Quaternius/Hairstyles/" + hairName);
                    if (hairPrefab == null)
                    {
                        Debug.LogWarning("[Gunz] Hair not found for " + name + ": " + hairName);
                    }
                    else
                    {
                        var hair = Object.Instantiate(hairPrefab, head);
                        hair.name = "Hair";
                        hair.transform.localPosition = Vector3.zero;
                        hair.transform.localRotation = Quaternion.identity;
                        Debug.Log("[Gunz] Hair added for " + name + ": " + hairName);
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError("[Gunz] Hair failed for " + name + ": " + e);
            }
            return wrapper;
        }

        // v6 diagnostics: find a child Transform by name, any depth.
        private static Transform FindDeep(Transform root, string childName)
        {
            if (root == null) return null;
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == childName) return t;
            return null;
        }
    }

    // Minimal HUD: HP + mode + rounds, top-left. Kept tiny so text cannot overlap.
    public class HudText : MonoBehaviour
    {
        public PlayerController Player;
        public MatchManager Match;
        private UnityEngine.UI.Text text;
        private GameObject lobbyBtn;

        void Start()
        {
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas == null)
            {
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
            rt.sizeDelta = new Vector2(900f, 90f);
            text = go.AddComponent<UnityEngine.UI.Text>();
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font != null) text.font = font;
            text.fontSize = 28;
            text.color = Color.white;
            text.alignment = TextAnchor.UpperLeft;

            lobbyBtn = new GameObject("LobbyButton");
            lobbyBtn.transform.SetParent(canvas.transform, false);
            var brt = lobbyBtn.AddComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.5f, 0.5f); brt.anchorMax = new Vector2(0.5f, 0.5f);
            brt.anchoredPosition = new Vector2(0f, -200f);
            brt.sizeDelta = new Vector2(400f, 110f);
            var img = lobbyBtn.AddComponent<Image>();
            img.color = new Color(0.8f, 0.65f, 0.1f, 1f);
            var btn = lobbyBtn.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => Match?.ReturnToLobby());
            var label = new GameObject("Label");
            label.transform.SetParent(lobbyBtn.transform, false);
            var lrt = label.AddComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero; lrt.offsetMax = Vector2.zero;
            var ltext = label.AddComponent<UnityEngine.UI.Text>();
            ltext.text = "LOBBY";
            if (font != null) ltext.font = font;
            ltext.fontSize = 40;
            ltext.color = Color.white;
            ltext.alignment = TextAnchor.MiddleCenter;
            lobbyBtn.SetActive(false);
        }

        void Update()
        {
            if (text == null) return;
            int php = Player != null ? Player.Hp : 0;
            int alive = 0, enemies = 0;
            if (Match != null)
                foreach (var f in Match.Fighters)
                    if (f.IsAlive && !f.Waiting) { alive++; if (f.Team != 0) enemies++; }
            string mode = Match != null && Match.Mode == MatchMode.ClanWar
                ? $"CLAN WAR R{Match.Round}  {Match.Score[0]}-{Match.Score[1]}"
                : "DUEL";
            text.text = $"GUNZ M2  •  {mode}  •  YOU {php} HP  •  ENEMIES {enemies}  •  ALIVE {alive}";
            if (Match != null && Match.MatchOver)
            {
                text.text = $"GUNZ M2  •  {Match.ResultText}  •  {Match.Score[0]}-{Match.Score[1]}";
                if (lobbyBtn != null) lobbyBtn.SetActive(true);
            }
        }
    }
}
