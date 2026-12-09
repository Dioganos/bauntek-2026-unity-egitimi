using UnityEngine;
using UnityEngine.UIElements;

namespace JamDemo
{
    /// <summary>Üst ortada büyük skor etiketi. Tween katmanı ScoreElement'i büyütüp küçültür.</summary>
    [RequireComponent(typeof(UIDocument))]
    public class JuiceHud : MonoBehaviour
    {
        [SerializeField] ScoreCounter score;
        [SerializeField] StyleSheet styleSheet;

        Label scoreLabel;

        public VisualElement ScoreElement => scoreLabel;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            if (root == null) return;
            if (styleSheet != null) root.styleSheets.Add(styleSheet);

            var box = new VisualElement { pickingMode = PickingMode.Ignore };
            box.AddToClassList("juice-hud");
            var caption = new Label("SKOR") { pickingMode = PickingMode.Ignore };
            caption.AddToClassList("juice-hud__caption");
            scoreLabel = new Label("0") { pickingMode = PickingMode.Ignore };
            scoreLabel.AddToClassList("juice-hud__score");
            box.Add(caption);
            box.Add(scoreLabel);
            root.Add(box);

            if (score != null)
            {
                score.onScoreChanged.AddListener(OnScoreChanged);
                OnScoreChanged(score.Score);
            }
        }

        void OnDisable()
        {
            if (score != null) score.onScoreChanged.RemoveListener(OnScoreChanged);
        }

        void OnScoreChanged(int value)
        {
            if (scoreLabel != null) scoreLabel.text = value.ToString();
        }
    }
}
