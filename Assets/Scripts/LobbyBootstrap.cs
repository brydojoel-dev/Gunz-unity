// Gunz — fresh Unity restart, M1.
// Lobby screen (separate from the game, not piled up): title + PLAY.
// M1: PLAY loads the Duel Hall. M3 adds Mode Select / Store / Options
// as separate screens from here.
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Gunz
{
    public class LobbyBootstrap : MonoBehaviour
    {
        void Start()
        {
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

            AddText(canvasGo.transform, "GUNZ", new Vector2(0f, 300f), 96);
            AddText(canvasGo.transform, "THE DUEL  •  M1 PROTOTYPE",
                new Vector2(0f, 180f), 36);
            AddText(canvasGo.transform, "1 character  •  Duel Hall  •  1 bot",
                new Vector2(0f, 120f), 30);

            var btnGo = new GameObject("PlayButton");
            btnGo.transform.SetParent(canvasGo.transform, false);
            var rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, -100f);
            rt.sizeDelta = new Vector2(400f, 120f);
            var img = btnGo.AddComponent<Image>();
            img.color = new Color(0.8f, 0.65f, 0.1f, 1f);
            var btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => SceneManager.LoadScene("DuelHall"));
            AddText(btnGo.transform, "PLAY", Vector2.zero, 48);
        }

        private static void AddText(Transform parent, string s, Vector2 pos, int size)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(900f, 120f);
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
