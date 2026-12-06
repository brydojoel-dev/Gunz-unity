// Gunz — fresh Unity restart, M2.
// Lobby screen (separate from the game, not piled up): title, mode
// select (Duel Hall / Town / Clan War 4v4), and a separate Store
// screen for the 23 premium outfits with a live preview fighter.
// M2: PLAY loads the picked mode + map; M1 only had Duel Hall.
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Gunz
{
    public class LobbyBootstrap : MonoBehaviour
    {
        private ShopUI shop;

        void Start()
        {
            // DEBUG ONLY (Build #8-debug): same on-screen diagnostics in
            // the Lobby, so the user can screenshot the RES check before
            // ever tapping PLAY. Delete before any release build.
            gameObject.AddComponent<GunzDebugOverlay>();

            var canvasGo = new GameObject("LobbyUI");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            canvasGo.AddComponent<GraphicRaycaster>();
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();

            shop = gameObject.AddComponent<ShopUI>();

            AddText(canvasGo.transform, "GUNZ", new Vector2(0f, 420f), 96);
            AddText(canvasGo.transform, "THE DUEL  •  M2",
                new Vector2(0f, 300f), 36);
            AddText(canvasGo.transform, "Animations  •  Town  •  Clan War 4v4  •  All outfits",
                new Vector2(0f, 240f), 28);

            AddModeButton(canvasGo.transform, "DUEL HALL", new Vector2(0f, 80f),
                () => { GameMode.Mode = MatchMode.Duel; GameMode.Map = MapKind.DuelHall; SceneManager.LoadScene("DuelHall"); });
            AddModeButton(canvasGo.transform, "TOWN", new Vector2(0f, -60f),
                () => { GameMode.Mode = MatchMode.Duel; GameMode.Map = MapKind.Town; SceneManager.LoadScene("DuelHall"); });
            AddModeButton(canvasGo.transform, "CLAN WAR 4v4", new Vector2(0f, -200f),
                () => { GameMode.Mode = MatchMode.ClanWar; GameMode.Map = MapKind.DuelHall; SceneManager.LoadScene("DuelHall"); });
            AddModeButton(canvasGo.transform, "STORE — OUTFITS", new Vector2(0f, -340f),
                () => shop.Open());
        }

        private void AddModeButton(Transform parent, string label, Vector2 pos, System.Action onClick)
        {
            var btnGo = new GameObject("Btn_" + label);
            btnGo.transform.SetParent(parent, false);
            var rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(560f, 110f);
            var img = btnGo.AddComponent<Image>();
            img.color = new Color(0.8f, 0.65f, 0.1f, 1f);
            var btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => onClick());
            AddText(btnGo.transform, label, Vector2.zero, 40);
        }

        private static void AddText(Transform parent, string s, Vector2 pos, int size)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(1000f, 120f);
            var text = go.AddComponent<Text>();
            text.text = s;
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font != null) text.font = font;
            text.fontSize = size;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
        }
    }
}
