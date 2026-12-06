// Gunz — M2. ShopUI: the Store screen, as its own panel in the Lobby.
// 23 premium sets, paged 6 per page, tap a set to see it on a live
// preview fighter (female base, fighting stance, slowly turning) and
// EQUIP to save it — the game dresses the player in the equipped set
// on spawn. All items free in this build. The panel is a separate
// screen from the Lobby buttons, not piled on top of them.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Gunz
{
    public class ShopUI : MonoBehaviour
    {
        private const string SaveKey = "gunz_equipped_set";
        private const int PageSize = 6;

        private GameObject panel;
        private GameObject previewRoot;
        private GameObject previewModel;
        private int page;
        private string selectedSetId = "clan_war";
        private readonly List<GameObject> pageButtons = new List<GameObject>();
        private Text infoText;

        public string EquippedSetId => PlayerPrefs.GetString(SaveKey, "clan_war");

        void Start()
        {
            selectedSetId = EquippedSetId;
            BuildPanel();
            panel.SetActive(false);
        }

        void Update()
        {
            if (previewRoot != null && previewRoot.activeSelf)
                previewRoot.transform.Rotate(0f, 25f * Time.deltaTime, 0f);
        }

        public void Open()
        {
            panel.SetActive(true);
            ShowPage(0);
            RebuildPreview();
        }

        public void Close()
        {
            panel.SetActive(false);
            if (previewRoot != null) previewRoot.SetActive(false);
        }

        public bool IsOpen => panel != null && panel.activeSelf;

        private void BuildPanel()
        {
            panel = new GameObject("StorePanel");
            panel.transform.SetParent(transform, false);
            var canvas = panel.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = panel.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            panel.AddComponent<GraphicRaycaster>();

            var bg = new GameObject("Bg");
            bg.transform.SetParent(panel.transform, false);
            var brt = bg.AddComponent<RectTransform>();
            brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one;
            brt.offsetMin = Vector2.zero; brt.offsetMax = Vector2.zero;
            var bimg = bg.AddComponent<Image>();
            bimg.color = new Color(0.05f, 0.05f, 0.08f, 0.95f);

            AddLabel(panel.transform, "STORE — PREMIUM OUTFITS",
                new Vector2(0f, 850f), 44);
            infoText = AddLabel(panel.transform, "", new Vector2(0f, 780f), 28);
            infoText.color = new Color(0.85f, 0.75f, 0.4f);

            AddNavButton("PREV", new Vector2(-350f, -820f), () => ShowPage(page - 1));
            AddNavButton("NEXT", new Vector2(-100f, -820f), () => ShowPage(page + 1));
            AddNavButton("EQUIP", new Vector2(200f, -820f), EquipSelected);
            AddNavButton("CLOSE", new Vector2(420f, -820f), Close);

            // Preview fighter: female base, in front of the Lobby camera
            // (camera sits at z=-10 looking +Z), slowly turning.
            previewRoot = new GameObject("PreviewFighter");
            previewRoot.transform.position = new Vector3(0f, 0f, -5.5f);
            previewRoot.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            previewRoot.SetActive(false);
        }

        private void ShowPage(int p)
        {
            int pages = (Shop.ShopInventory.Sets.Count + PageSize - 1) / PageSize;
            page = Mathf.Clamp(p, 0, pages - 1);
            foreach (var b in pageButtons) Object.Destroy(b);
            pageButtons.Clear();
            float y = 640f;
            for (int i = page * PageSize; i < Mathf.Min((page + 1) * PageSize, Shop.ShopInventory.Sets.Count); i++)
            {
                var set = Shop.ShopInventory.Sets[i];
                var captured = set;
                var btn = AddSetButton(set.Name, new Vector2(0f, y), () =>
                {
                    selectedSetId = captured.Id;
                    infoText.text = captured.Name + " — " + captured.Look;
                    RebuildPreview();
                });
                pageButtons.Add(btn);
                y -= 110f;
            }
            var first = Shop.ShopInventory.Sets[page * PageSize];
            infoText.text = first.Name + " — " + first.Look;
            selectedSetId = first.Id;
            RebuildPreview();
        }

        private void RebuildPreview()
        {
            if (previewModel != null) Object.Destroy(previewModel);
            if (previewRoot == null) return;
            previewRoot.SetActive(true);
            var prefab = Resources.Load<GameObject>(
                "Characters/Quaternius/Base/Superhero_Female_FullBody");
            if (prefab == null) return;
            previewModel = Object.Instantiate(prefab, previewRoot.transform, false);
            previewModel.transform.localPosition = Vector3.zero;
            previewModel.transform.localRotation = Quaternion.identity;
            try
            {
                var anim = previewModel.GetComponent<Animator>()
                    ?? previewModel.AddComponent<Animator>();
                var look = OutfitSets.Find(selectedSetId);
                OutfitAssembler.ApplySet(anim, look, true);
                var pa = previewModel.GetComponent<ProceduralAnimator>()
                    ?? previewModel.AddComponent<ProceduralAnimator>();
                pa.Weapon = PlayerController.WeaponKind.Sword;
            }
            catch (System.Exception e)
            {
                Debug.LogError("[Gunz] Preview failed: " + e);
            }
        }

        private void EquipSelected()
        {
            PlayerPrefs.SetString(SaveKey, selectedSetId);
            PlayerPrefs.Save();
            GameMode.EquippedSetId = selectedSetId;
            infoText.text = "EQUIPPED: " + selectedSetId.ToUpper();
        }

        private Text AddLabel(Transform parent, string s, Vector2 pos, int size)
        {
            var go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(1000f, 80f);
            var text = go.AddComponent<Text>();
            text.text = s;
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font != null) text.font = font;
            text.fontSize = size;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            return text;
        }

        private GameObject AddSetButton(string label, Vector2 pos, System.Action onClick)
        {
            var go = new GameObject("SetBtn");
            go.transform.SetParent(panel.transform, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(900f, 90f);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.15f, 0.15f, 0.22f, 0.9f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => onClick());
            var txt = new GameObject("Label");
            txt.transform.SetParent(go.transform, false);
            var trt = txt.AddComponent<RectTransform>();
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;
            var text = txt.AddComponent<Text>();
            text.text = label;
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font != null) text.font = font;
            text.fontSize = 30;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            return go;
        }

        private void AddNavButton(string label, Vector2 pos, System.Action onClick)
        {
            var go = new GameObject("Nav_" + label);
            go.transform.SetParent(panel.transform, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(200f, 90f);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.8f, 0.65f, 0.1f, 1f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => onClick());
            var txt = new GameObject("Label");
            txt.transform.SetParent(go.transform, false);
            var trt = txt.AddComponent<RectTransform>();
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;
            var text = txt.AddComponent<Text>();
            text.text = label;
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font != null) text.font = font;
            text.fontSize = 28;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
        }
    }
}
