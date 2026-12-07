using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HelixJump.Gameplay
{
    [DisallowMultipleComponent]
    public sealed class RunHud : MonoBehaviour
    {
        private const string DefaultFont = "Arial.ttf";
        private const string PointerHelp = "Swipe or drag to rotate";
        private const string KeyboardHelp = "Drag or use A/D to rotate   •   R to restart";

        private readonly Vector2 _center = new Vector2(0.5f, 0.5f);
        private readonly Vector2 _topCenter = new Vector2(0.5f, 1f);
        private readonly Color _panelColor = new Color(0.08f, 0.11f, 0.18f, 0.94f);
        private readonly Color _accentColor = new Color(0.24f, 0.7f, 0.85f);

        private Font _font;
        private GameObject _result;
        private Text _progress;
        private Text _headline;

        public event Action RetryRequested;

        private void Awake()
        {
            _font = Resources.GetBuiltinResource<Font>(DefaultFont);

            var canvasObject = new GameObject("Run HUD", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;

            RectTransform canvasRect = (RectTransform)canvasObject.transform;
            _progress = MakeText(canvasRect, "Progress", _topCenter, new Vector2(0f, -52f), new Vector2(390f, 52f), 31);
            _progress.fontStyle = FontStyle.Bold;
            Text help = MakeText(canvasRect, "Controls", _topCenter, new Vector2(0f, -91f), new Vector2(470f, 34f), 18);
            help.text = Application.isMobilePlatform ? PointerHelp : KeyboardHelp;

            RectTransform panel = MakeElement(canvasRect, "Run Result", _center, Vector2.zero, new Vector2(380f, 210f));
            panel.gameObject.AddComponent<Image>().color = _panelColor;
            _result = panel.gameObject;
            _headline = MakeText(panel, "Result", _center, new Vector2(0f, 40f), new Vector2(350f, 60f), 33);
            _headline.fontStyle = FontStyle.Bold;

            RectTransform retry = MakeElement(panel, "Restart", _center, new Vector2(0f, -40f), new Vector2(220f, 64f));
            Image retryImage = retry.gameObject.AddComponent<Image>();
            retryImage.color = _accentColor;
            Button retryButton = retry.gameObject.AddComponent<Button>();
            retryButton.targetGraphic = retryImage;
            retryButton.onClick.AddListener(() => RetryRequested?.Invoke());
            Text retryText = MakeText(retry, "Button Label", _center, Vector2.zero, new Vector2(220f, 64f), 24);
            retryText.color = _panelColor;
            retryText.fontStyle = FontStyle.Bold;
            retryText.text = "Play again";

            _result.SetActive(false);
        }

        private void Start()
        {
            if (EventSystem.current != null)
                return;

            var eventSystem = new GameObject("Run Event System", typeof(EventSystem), typeof(StandaloneInputModule));
            eventSystem.transform.SetParent(transform, false);
        }

        public void Show(RunStatus status, int floorsPassed, int floorCount)
        {
            _progress.text = $"Floors {floorsPassed} / {floorCount}";
            _result.SetActive(status != RunStatus.Playing);
            _headline.text = status == RunStatus.Won ? "Tower cleared!" : "Try again";
        }

        private Text MakeText(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size, int fontSize)
        {
            RectTransform rect = MakeElement(parent, name, anchor, position, size);
            Text text = rect.gameObject.AddComponent<Text>();
            text.font = _font;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            Shadow shadow = rect.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.5f);
            return text;
        }

        private RectTransform MakeElement(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var element = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)element.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }
    }
}
