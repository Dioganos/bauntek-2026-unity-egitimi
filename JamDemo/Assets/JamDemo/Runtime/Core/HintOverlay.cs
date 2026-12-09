using UnityEngine;
using UnityEngine.UIElements;

namespace JamDemo
{
    /// <summary>Sol üstte sahne adı, tuş ipuçları ve değişken bir durum satırı gösterir.</summary>
    [RequireComponent(typeof(UIDocument))]
    public class HintOverlay : MonoBehaviour
    {
        [SerializeField] string title = "Demo";
        [SerializeField, TextArea(2, 8)] string hints = "ESC: menü";
        [SerializeField] string status = string.Empty;
        [SerializeField] StyleSheet styleSheet;

        Label statusLabel;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            if (root == null) return;
            if (styleSheet != null) root.styleSheets.Add(styleSheet);

            var box = new VisualElement { name = "overlay", pickingMode = PickingMode.Ignore };
            box.AddToClassList("overlay");
            box.Add(MakeLabel(title, "overlay__title"));
            box.Add(MakeLabel(hints, "overlay__hints"));
            statusLabel = MakeLabel(status, "overlay__status");
            box.Add(statusLabel);
            root.Add(box);
        }

        public void SetStatus(string text)
        {
            status = text;
            if (statusLabel != null) statusLabel.text = text;
        }

        static Label MakeLabel(string text, string className)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            label.AddToClassList(className);
            return label;
        }
    }
}
