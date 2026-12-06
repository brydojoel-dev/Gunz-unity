// Gunz — DEBUG ONLY, for the Build #8-debug diagnostic build.
// On-screen spawn diagnostics: shows, on the phone itself, whether the
// fighter's pose/outfit/hair/weapons actually exist at runtime — no
// logcat needed, the user just screenshots it.
// The overlay subscribes to Application.logMessageReceived, so every
// "[Gunz] ..." spawn/outfit log line shows on screen with a timestamp,
// plus a live arm-rotation sample that proves whether the procedural
// animator is actually moving the bones (if ARM deg-from-bind stays 0,
// LateUpdate never posed the fighter; if it moves, the animator runs
// and the stance vectors themselves are the problem).
// REMOVE before any release build: delete this file AND the
// AddComponent lines in GameBootstrap.Start and LobbyBootstrap.Start.
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace Gunz
{
    public class GunzDebugOverlay : MonoBehaviour
    {
        private Text text;
        private float nextSample;
        private Quaternion bindArm = Quaternion.identity;
        private bool haveBind;
        private Quaternion lastUpdateArm = Quaternion.identity;
        private Quaternion lastEofArm = Quaternion.identity;
        private bool haveEof;
        private readonly List<string> errors = new List<string>();
        private readonly List<string> logLines = new List<string>();
        private string logPath;
        private string resCheck = "?";
        private int sampleCount;

        void Awake()
        {
            // Subscribe FIRST — GameBootstrap adds this component at the
            // top of Start(), before any fighter spawns, so the [Gunz]
            // spawn logs below are captured, not missed.
            Application.logMessageReceived += OnLog;
            logPath = Path.Combine(Application.persistentDataPath, "gunz-debug.txt");
            // Resources check, once: do the outfit pieces even load?
            var body = Resources.Load<GameObject>("Characters/Quaternius/Outfits/Female_Ranger_Body");
            var hair = Resources.Load<GameObject>("Characters/Quaternius/Hairstyles/Hair_Long");
            var baseF = Resources.Load<GameObject>("Characters/Quaternius/Base/Superhero_Female_FullBody");
            resCheck = "RES body=" + (body != null ? "OK" : "NULL")
                + " hair=" + (hair != null ? "OK" : "NULL")
                + " base=" + (baseF != null ? "OK" : "NULL");
            BuildCanvas();
            StartCoroutine(SampleEndOfFrame());
        }

        void OnDestroy()
        {
            Application.logMessageReceived -= OnLog;
        }

        // Every log line, all types, newest kept — timestamps so the user
        // can tell spawn-time lines from later ones.
        private void OnLog(string condition, string stackTrace, LogType type)
        {
            string line = "[t=" + Time.time.ToString("F1") + "s] [" + type + "] " + condition;
            if (line.Length > 180) line = line.Substring(0, 180) + "...";
            logLines.Add(line);
            if (logLines.Count > 24) logLines.RemoveAt(0);
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
            {
                errors.Add("[" + type + "] " + condition);
                if (errors.Count > 5) errors.RemoveAt(0);
            }
        }

        private void BuildCanvas()
        {
            var canvasGo = new GameObject("DebugCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 999;
            canvasGo.AddComponent<GraphicRaycaster>();
            var bgGo = new GameObject("DebugBackground");
            bgGo.transform.SetParent(canvasGo.transform, false);
            var bgRt = bgGo.AddComponent<RectTransform>();
            bgRt.anchorMin = new Vector2(0f, 1f); bgRt.anchorMax = new Vector2(1f, 1f);
            bgRt.anchoredPosition = new Vector2(0f, -120f);
            bgRt.sizeDelta = new Vector2(0f, 900f);
            var bg = bgGo.AddComponent<Image>();
            bg.color = new Color(0f, 0f, 0f, 0.55f);
            var go = new GameObject("DebugText");
            go.transform.SetParent(canvasGo.transform, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f); rt.anchorMax = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(10f, -120f);
            rt.sizeDelta = new Vector2(-20f, 900f);
            text = go.AddComponent<Text>();
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font != null) text.font = font;
            text.fontSize = 20;
            text.color = Color.yellow;
            text.alignment = TextAnchor.UpperLeft;
        }

        private System.Collections.IEnumerator SampleEndOfFrame()
        {
            while (true)
            {
                yield return new WaitForEndOfFrame();
                var arm = FindArm();
                if (arm != null)
                {
                    lastEofArm = arm.localRotation;
                    haveEof = true;
                }
            }
        }

        private Transform FindArm()
        {
            var rig = FindPlayerRig();
            return rig != null ? rig.UpperArmR : null;
        }

        private FighterRig FindPlayerRig()
        {
            foreach (var p in Object.FindObjectsOfType<ProceduralAnimator>())
            {
                if (p == null || p.IsBot) continue;
                return p.gameObject.GetComponent<FighterRig>();
            }
            return null;
        }

        void Update()
        {
            if (Time.time < nextSample) return;
            nextSample = Time.time + 0.25f;
            sampleCount++;
            string report;
            try { report = BuildReport(); }
            catch (System.Exception e) { report = "DEBUG OVERLAY ERROR: " + e; }
            if (text != null) text.text = report;
            try { File.WriteAllText(logPath, report); } catch (System.Exception) { }
        }

        private string BuildReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine("== GUNZ DEBUG (Build #8-debug) ==");
            sb.AppendLine(resCheck);
            sb.AppendLine("log: " + logPath);

            var procs = Object.FindObjectsOfType<ProceduralAnimator>();
            sb.AppendLine("ProceduralAnimators: " + procs.Length);
            var rig = FindPlayerRig();
            sb.AppendLine("PlayerRig: " + (rig == null ? "NULL" : ("found Ready=" + rig.Ready
                + " bones=" + rig.FoundBoneCount() + "/20 missing=" + rig.MissingBoneNames()
                + " Head=" + (rig.Head != null ? "OK" : "NULL")
                + " ArmR=" + (rig.UpperArmR != null ? "OK" : "NULL"))));

            var arm = FindArm();
            if (arm != null)
            {
                if (!haveBind) { bindArm = arm.localRotation; haveBind = true; }
                lastUpdateArm = arm.localRotation;
                var e = arm.localRotation.eulerAngles;
                sb.AppendLine("ARM @Update euler: " + e.ToString("F0"));
                sb.AppendLine("ARM deg from bind: "
                    + Quaternion.Angle(bindArm, lastUpdateArm).ToString("F1"));
                if (haveEof)
                {
                    var ee = lastEofArm.eulerAngles;
                    sb.AppendLine("ARM @EndOfFrame euler: " + ee.ToString("F0"));
                    sb.AppendLine("ARM EoF deg from bind: "
                        + Quaternion.Angle(bindArm, lastEofArm).ToString("F1"));
                }
                else sb.AppendLine("ARM @EndOfFrame: waiting...");
            }
            else sb.AppendLine("ARM: no rig/arm found");

            // Outfit / hair / weapons on the player model.
            ProceduralAnimator playerProc = null;
            foreach (var p in procs) if (p != null && !p.IsBot) { playerProc = p; break; }
            if (playerProc != null)
            {
                var model = playerProc.gameObject;
                int outfitPieces = 0, smrs = 0;
                bool hairFound = false, swordFound = false, swordOn = false;
                bool gunFound = false, gunOn = false;
                foreach (var t in model.GetComponentsInChildren<Transform>(true))
                {
                    if (t.name.StartsWith("Female_") || t.name.StartsWith("Male_")) outfitPieces++;
                    if (t.name == "Hair") hairFound = true;
                    if (t.name == "GoldenSword") { swordFound = true; swordOn = t.gameObject.activeInHierarchy; }
                    if (t.name == "BreakerShotgun") { gunFound = true; gunOn = t.gameObject.activeInHierarchy; }
                }
                foreach (var s in model.GetComponentsInChildren<SkinnedMeshRenderer>(true)) smrs++;
                var anim = model.GetComponent<Animator>();
                sb.AppendLine("OutfitPieceRoots: " + outfitPieces + " SkinnedMeshes: " + smrs);
                sb.AppendLine("Hair: " + (hairFound ? "YES" : "NO")
                    + " Sword: " + (swordFound ? (swordOn ? "YES/on" : "YES/off") : "NO")
                    + " Gun: " + (gunFound ? (gunOn ? "YES/on" : "YES/off") : "NO"));
                sb.AppendLine("Animator: " + (anim == null ? "NONE"
                    : ("controller=" + (anim.runtimeAnimatorController != null ? "SET" : "null")
                    + " avatar=" + (anim.avatar != null ? "SET" : "null"))));
            }
            else sb.AppendLine("Player ProceduralAnimator: NONE");

            // The [Gunz] spawn/outfit lines, newest first — the actual
            // diagnostic. If this section is empty, the spawn code never
            // logged, which is itself the answer.
            sb.AppendLine("-- [Gunz] log (last 12) --");
            int shown = 0;
            for (int i = logLines.Count - 1; i >= 0 && shown < 12; i--)
            {
                if (logLines[i].Contains("[Gunz]")) { sb.AppendLine(logLines[i]); shown++; }
            }
            if (shown == 0) sb.AppendLine("(no [Gunz] lines captured)");

            sb.AppendLine("-- recent errors (" + errors.Count + ") --");
            foreach (var e in errors) sb.AppendLine(e);
            sb.AppendLine("samples: " + sampleCount);
            return sb.ToString();
        }
    }
}
