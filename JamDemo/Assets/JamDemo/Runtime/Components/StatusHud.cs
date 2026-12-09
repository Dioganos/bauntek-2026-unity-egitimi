using UnityEngine;
using UnityEngine.UIElements;

namespace JamDemo
{
    /// <summary>Sağ üstte can ve skoru gösteren basit UI Toolkit etiketi.</summary>
    [RequireComponent(typeof(UIDocument))]
    public class StatusHud : MonoBehaviour
    {
        [SerializeField] Health health;
        [SerializeField] ScoreCounter score;
        [SerializeField] StyleSheet styleSheet;

        Label label;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            if (root == null) return;
            if (styleSheet != null) root.styleSheets.Add(styleSheet);

            label = new Label { pickingMode = PickingMode.Ignore };
            label.AddToClassList("status");
            root.Add(label);

            if (health != null) health.onChanged.AddListener(OnHealthChanged);
            if (score != null) score.onScoreChanged.AddListener(OnScoreChanged);
            Refresh();
        }

        void OnDisable()
        {
            if (health != null) health.onChanged.RemoveListener(OnHealthChanged);
            if (score != null) score.onScoreChanged.RemoveListener(OnScoreChanged);
        }

        void OnHealthChanged(int current, int max) => Refresh();
        void OnScoreChanged(int value) => Refresh();

        void Refresh()
        {
            if (label == null) return;
            int hp = health != null ? health.Current : 0;
            int max = health != null ? health.Max : 0;
            int points = score != null ? score.Score : 0;
            label.text = $"Can {hp}/{max}   Skor {points}";
        }
    }
}
