using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace JamDemo.Tweening
{
    /// <summary>UI Toolkit elemanını DOTween.To ile kaydırır ve bar doldurur.</summary>
    [RequireComponent(typeof(UIDocument))]
    public class UiToolkitTween : MonoBehaviour
    {
        [SerializeField] StyleSheet styleSheet;
        [SerializeField] Key key = Key.Digit5;
        [SerializeField] float travel = 420f;
        [SerializeField, Min(0.05f)] float duration = 0.6f;

        VisualElement card;
        VisualElement fill;
        float offset;
        float fillRatio;
        bool atEnd;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            if (root == null) return;
            if (styleSheet != null) root.styleSheets.Add(styleSheet);

            var lane = new VisualElement { pickingMode = PickingMode.Ignore };
            lane.AddToClassList("tween-lane");

            card = new Label("DOTween.To") { pickingMode = PickingMode.Ignore };
            card.AddToClassList("tween-card");

            var bar = new VisualElement { pickingMode = PickingMode.Ignore };
            bar.AddToClassList("tween-bar");
            fill = new VisualElement { pickingMode = PickingMode.Ignore };
            fill.AddToClassList("tween-bar__fill");
            bar.Add(fill);

            lane.Add(card);
            lane.Add(bar);
            root.Add(lane);
            ApplyStyles();
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard[key].wasPressedThisFrame) Play();
        }

        public void Play()
        {
            atEnd = !atEnd;
            DOTween.Kill(this);

            DOTween.To(() => offset, v => { offset = v; ApplyStyles(); }, atEnd ? travel : 0f, duration)
                .SetEase(Ease.OutBack)
                .SetTarget(this)
                .SetLink(gameObject);

            DOTween.To(() => fillRatio, v => { fillRatio = v; ApplyStyles(); }, atEnd ? 1f : 0f, duration * 1.4f)
                .SetEase(Ease.OutCubic)
                .SetTarget(this)
                .SetLink(gameObject);
        }

        void ApplyStyles()
        {
            if (card != null) card.style.translate = new Translate(new Length(offset, LengthUnit.Pixel), new Length(0f, LengthUnit.Pixel));
            if (fill != null) fill.style.width = Length.Percent(fillRatio * 100f);
        }
    }
}
