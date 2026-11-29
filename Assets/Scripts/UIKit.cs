using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UnicornJungle
{
    /// <summary>Small helpers to build rounded, colorful UI entirely from code.</summary>
    public static class UIKit
    {
        public static Font font;
        static Sprite rounded;

        public static readonly Color Ink = LevelTheme.Hex("2b2140");
        public static readonly Color Dark = new Color(0.08f, 0.2f, 0.12f, 0.72f);
        public static readonly Color Pink = LevelTheme.Hex("ff5c9e");
        public static readonly Color Green = LevelTheme.Hex("2fbf5a");
        public static readonly Color Orange = LevelTheme.Hex("ffa51f");
        public static readonly Color Blue = LevelTheme.Hex("3aa0ff");
        public static readonly Color Purple = LevelTheme.Hex("8a5cf6");
        public static readonly Color Gold = LevelTheme.Hex("ffd166");
        public static readonly Color Cyan = LevelTheme.Hex("4ff0ff");

        public static void Init()
        {
            font = Resources.Load<Font>("Fonts/Fredoka");
            if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            rounded = MakeRounded(64, 24);
        }

        static Sprite MakeRounded(int size, int radius)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float cx = Mathf.Clamp(x + 0.5f, radius, size - radius);
                    float cy = Mathf.Clamp(y + 0.5f, radius, size - radius);
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                    byte a = (byte)(Mathf.Clamp01(radius - d + 0.5f) * 255);
                    px[y * size + x] = new Color32(255, 255, 255, a);
                }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
        }

        public static Canvas MakeCanvas(Transform parent)
        {
            var go = new GameObject("UI");
            go.transform.SetParent(parent, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.6f;
            go.AddComponent<GraphicRaycaster>();

            if (EventSystem.current == null)
            {
                var es = new GameObject("EventSystem");
                es.transform.SetParent(parent, false);
                es.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
                es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
                es.AddComponent<StandaloneInputModule>();
#endif
            }
            return canvas;
        }

        public static RectTransform Rect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        public static RectTransform Full(string name, Transform parent)
        {
            var rt = Rect(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            return rt;
        }

        public static Image Panel(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Color c)
        {
            var rt = Rect("Panel", parent, anchor, anchor, pos, size);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = rounded;
            img.type = Image.Type.Sliced;
            img.color = c;
            return img;
        }

        public static Image Fill(Transform parent, Color c)
        {
            var rt = Full("Fill", parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = c;
            return img;
        }

        public static Text Label(Transform parent, string text, int size, Color c, Vector2 anchor, Vector2 pos, Vector2 box,
            TextAnchor align = TextAnchor.MiddleCenter, bool outline = true)
        {
            var rt = Rect("Text", parent, anchor, anchor, pos, box);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = size;
            t.color = c;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            if (outline)
            {
                var o = rt.gameObject.AddComponent<Outline>();
                o.effectColor = new Color(0.17f, 0.1f, 0.3f, 0.9f);
                o.effectDistance = new Vector2(3, -3);
            }
            return t;
        }

        public static Button Button(Transform parent, string text, Color c, Vector2 anchor, Vector2 pos, Vector2 size, UnityAction onClick, int fontSize = 46)
        {
            var img = Panel(parent, anchor, pos, size, c);
            var shadow = img.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0, 0, 0, 0.35f);
            shadow.effectDistance = new Vector2(0, -8);
            var b = img.gameObject.AddComponent<Button>();
            var colors = b.colors;
            colors.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
            colors.disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.6f);
            b.colors = colors;
            b.onClick.AddListener(() => Sfx.Play(Sfx.Click));
            if (onClick != null) b.onClick.AddListener(onClick);
            var t = Label(img.transform, text, fontSize, Color.white, new Vector2(0.5f, 0.5f), Vector2.zero, size);
            t.name = "Label";
            return b;
        }

        public static void SetButtonText(Button b, string text)
        {
            var t = b.GetComponentInChildren<Text>();
            if (t != null) t.text = text;
        }

        /// <summary>A progress bar; returns the fill image (set fillAmount 0..1).</summary>
        public static Image Bar(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Color back, Color fill)
        {
            var bg = Panel(parent, anchor, pos, size, back);
            var f = Panel(bg.transform, new Vector2(0, 0.5f), Vector2.zero, size, fill);
            var rt = f.rectTransform;
            rt.pivot = new Vector2(0, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            return f;
        }

        public static void SetBar(Image fill, float amount, float fullWidth)
        {
            var rt = fill.rectTransform;
            rt.sizeDelta = new Vector2(Mathf.Max(fill.rectTransform.sizeDelta.y, fullWidth * Mathf.Clamp01(amount)), rt.sizeDelta.y);
        }

        /// <summary>A small diamond icon for crystals.</summary>
        public static Image Gem(Transform parent, Vector2 anchor, Vector2 pos, float size)
        {
            var img = Panel(parent, anchor, pos, new Vector2(size, size), Cyan);
            img.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            return img;
        }
    }
}
