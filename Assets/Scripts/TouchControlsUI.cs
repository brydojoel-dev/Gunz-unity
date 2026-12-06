// Gunz — fresh Unity restart, M1.
// Touch controls, built in code (no Editor layout needed).
// The web layout was PERFECT (user, Dec 4) — copy it, don't redesign:
//   stick bottom-left, 118 px ring | SHOOT 82 | SLASH 66 | JUMP 64
//   DASH 60 | BLOCK/FLIP 56 | weapon cluster top-right, macros right.
//   Hold SHOOT/SLASH + swipe aims. Orthodox + custom mapping that SAVES
//   (PlayerPrefs: button positions, including macro positions).
// Portrait reference resolution 1080 x 1920, CanvasScaler scale-with-
// screen-size. Buttons are Unity UI Buttons with pointer down/up so
// holds work (shoot hold = aim, slash hold = sword charge).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Gunz
{
    public class TouchControlsUI : MonoBehaviour
    {
        public PlayerController Player;
        public MacroSequencer MacroSequencer;

        private Vector2 stickOrigin;
        private Vector2 stickValue;
        private bool stickHeld;
        private int stickFingerId = -1;
        private Vector2 aimSwipeStart;
        private bool aiming;

        private const string SavePrefix = "gunz_btn_";

        void Start()
        {
            BuildUI();
        }

        void Update()
        {
            if (Player != null) Player.MoveInput = stickValue;
            // Hold SHOOT/SLASH + swipe aims: while aiming, swipe steers.
            if (aiming && Input.touchCount > 0)
            {
                foreach (var t in Input.touches)
                {
                    if (t.phase == TouchPhase.Moved && t.fingerId != stickFingerId)
                    {
                        var cam = Camera.main;
                        if (cam != null)
                            cam.transform.RotateAround(
                                Player.transform.position, Vector3.up,
                                -t.deltaPosition.x * 0.25f);
                    }
                }
            }
        }

        // --- UI construction -------------------------------------------------
        private Canvas canvas;
        private readonly Dictionary<string, RectTransform> buttons =
            new Dictionary<string, RectTransform>();

        private void BuildUI()
        {
            canvas = new GameObject("TouchUI").AddComponent<Canvas>();
            canvas.transform.SetParent(transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;
            canvas.gameObject.AddComponent<GraphicRaycaster>();
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();

            // Direction stick, bottom-left (118 px ring).
            AddStick(new Vector2(120f, 160f), GameConstants.StickRingPx);
            // Right cluster, bottom to top (portrait).
            AddButton("SHOOT", new Vector2(880f, 200f), GameConstants.ShootPx,
                () => { aiming = true; Player?.FireShotgun(); },
                () => { aiming = false; });
            AddButton("SLASH", new Vector2(760f, 320f), GameConstants.SlashPx,
                () => { aiming = true; Player?.Slash(); },
                () => { aiming = false; Player?.ReleaseSwordCharge(); });
            AddButton("JUMP", new Vector2(1000f, 340f), GameConstants.JumpPx,
                () => Player?.Jump(), null);
            AddButton("DASH", new Vector2(880f, 460f), GameConstants.DashPx,
                () => Player?.Dash(), null);
            AddButton("BLOCK", new Vector2(720f, 480f), GameConstants.BlockFlipPx,
                () => Player?.SetBlock(true),
                () => Player?.SetBlock(false));
            AddButton("FLIP", new Vector2(620f, 380f), GameConstants.BlockFlipPx,
                () => Player?.SwordFlip(), null);
            // Weapon cluster, top-right: one tap = weapon out + fire/slash.
            AddButton("SG1", new Vector2(880f, 1680f), 64f,
                () => { Player?.SwitchWeapon(PlayerController.WeaponKind.SG1); Player?.FireShotgun(); }, null);
            AddButton("SG2", new Vector2(760f, 1680f), 64f,
                () => { Player?.SwitchWeapon(PlayerController.WeaponKind.SG2); Player?.FireShotgun(); }, null);
            AddButton("SWORD", new Vector2(1000f, 1680f), 64f,
                () => { Player?.SwitchWeapon(PlayerController.WeaponKind.Sword); Player?.Slash(); }, null);
            // Macro cluster, right side (M1: 4 core macros; all 13 at M2).
            float macroY = 900f;
            foreach (var id in new[] { "slash_shot", "butterfly", "half_step", "rss" })
            {
                var def = MacroLibrary.All.Find(m => m.Id == id);
                if (def == null) continue;
                string label = def.Name.ToUpper();
                var captured = def;
                AddButton(label, new Vector2(980f, macroY), 56f,
                    () => MacroSequencer?.Start(captured), null);
                macroY += 110f;
            }
            LoadSavedPositions();
        }

        private void AddStick(Vector2 center, float ringPx)
        {
            stickOrigin = center;
            var go = new GameObject("Stick");
            go.transform.SetParent(canvas.transform, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = Vector2.zero;
            rt.anchoredPosition = center;
            rt.sizeDelta = new Vector2(ringPx * 2f, ringPx * 2f);
            var img = go.AddComponent<Image>();
            img.color = new Color(1f, 1f, 1f, 0.25f);
            var knob = new GameObject("Knob");
            knob.transform.SetParent(go.transform, false);
            var krt = knob.AddComponent<RectTransform>();
            krt.sizeDelta = new Vector2(ringPx, ringPx);
            krt.anchoredPosition = Vector2.zero;
            var kimg = knob.AddComponent<Image>();
            kimg.color = new Color(1f, 1f, 1f, 0.45f);
            var trig = go.AddComponent<EventTrigger>();
            AddTrigger(trig, EventTriggerType.PointerDown, e =>
            {
                stickHeld = true;
                stickFingerId = -1;
                UpdateStick(e, rt, krt, ringPx);
            });
            AddTrigger(trig, EventTriggerType.Drag, e => UpdateStick(e, rt, krt, ringPx));
            AddTrigger(trig, EventTriggerType.PointerUp, e =>
            {
                stickHeld = false;
                stickValue = Vector2.zero;
                krt.anchoredPosition = Vector2.zero;
            });
        }

        private void UpdateStick(PointerEventData e, RectTransform stickRt,
            RectTransform knob, float ringPx)
        {
            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                stickRt, e.position, e.pressEventCamera, out local);
            Vector2 v = Vector2.ClampMagnitude(local / ringPx, 1f);
            stickValue = new Vector2(v.x, v.y);
            knob.anchoredPosition = v * ringPx * 0.6f;
        }

        private void AddButton(string label, Vector2 pos, float sizePx,
            System.Action onDown, System.Action onUp)
        {
            var go = new GameObject("Btn_" + label);
            go.transform.SetParent(canvas.transform, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = Vector2.zero;
            rt.anchoredPosition = LoadPosition(label, pos);
            rt.sizeDelta = new Vector2(sizePx, sizePx);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.1f, 0.1f, 0.15f, 0.55f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            var txt = new GameObject("Label");
            txt.transform.SetParent(go.transform, false);
            var trt = txt.AddComponent<RectTransform>();
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;
            var text = txt.AddComponent<Text>();
            text.text = label;
            text.alignment = TextAnchor.MiddleCenter;
            text.fontSize = 22;
            text.color = Color.white;
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font != null) text.font = font;
            var trig = go.AddComponent<EventTrigger>();
            if (onDown != null) AddTrigger(trig, EventTriggerType.PointerDown, _ => onDown());
            if (onUp != null) AddTrigger(trig, EventTriggerType.PointerUp, _ => onUp());
            buttons[label] = rt;
        }

        private static void AddTrigger(EventTrigger trig, EventTriggerType type,
            System.Action<PointerEventData> action)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(data => action((PointerEventData)data));
            trig.triggers.Add(entry);
        }

        // --- Custom mapping that saves --------------------------------------
        private Vector2 LoadPosition(string label, Vector2 fallback)
        {
            string key = SavePrefix + label;
            if (!PlayerPrefs.HasKey(key + "_x")) return fallback;
            return new Vector2(PlayerPrefs.GetFloat(key + "_x"),
                PlayerPrefs.GetFloat(key + "_y"));
        }

        public void SavePosition(string label, Vector2 pos)
        {
            PlayerPrefs.SetFloat(SavePrefix + label + "_x", pos.x);
            PlayerPrefs.SetFloat(SavePrefix + label + "_y", pos.y);
            PlayerPrefs.Save();
            if (buttons.TryGetValue(label, out var rt)) rt.anchoredPosition = pos;
        }

        private void LoadSavedPositions()
        {
            // Positions are already applied in AddButton via LoadPosition.
        }
    }

    // List<T>.Find for MacroLibrary.All (IReadOnlyList) — small helper.
    internal static class MacroListExt
    {
        public static MacroDef Find(this System.Collections.Generic.IReadOnlyList<MacroDef> list,
            System.Func<MacroDef, bool> pred)
        {
            foreach (var m in list) if (pred(m)) return m;
            return null;
        }
    }
}
