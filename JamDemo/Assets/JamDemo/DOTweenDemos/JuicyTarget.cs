using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace JamDemo.Tweening
{
    /// <summary>Tuşla ya da tıklamayla tek bir juice efekti oynatır: punch scale, shake position, renk flash.</summary>
    public class JuicyTarget : MonoBehaviour, IPointerClickHandler
    {
        public enum Effect { PunchScale, ShakePosition, ColorFlash }

        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] Effect effect = Effect.PunchScale;
        [SerializeField] Key key = Key.Digit1;
        [SerializeField] Color flashColor = Color.white;

        Vector3 startScale;
        Vector3 startPosition;
        Material material;
        Color baseColor;

        void Awake()
        {
            startScale = transform.localScale;
            startPosition = transform.localPosition;
            var rend = GetComponent<Renderer>();
            if (rend != null)
            {
                material = rend.material; // örnek başına kopya
                baseColor = material.GetColor(BaseColorId);
            }
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard[key].wasPressedThisFrame) Play();
        }

        public void OnPointerClick(PointerEventData eventData) => Play();

        public void Play()
        {
            switch (effect)
            {
                case Effect.PunchScale:
                    transform.DOKill(true);
                    transform.localScale = startScale;
                    transform.DOPunchScale(startScale * 0.4f, 0.4f, 8, 0.8f).SetLink(gameObject);
                    break;
                case Effect.ShakePosition:
                    transform.DOKill(true);
                    transform.localPosition = startPosition;
                    transform.DOShakePosition(0.5f, 0.4f, 20).SetLink(gameObject);
                    break;
                case Effect.ColorFlash:
                    if (material == null) return;
                    material.DOKill();
                    material.SetColor(BaseColorId, baseColor);
                    material.DOColor(flashColor, BaseColorId, 0.06f)
                        .SetLoops(2, LoopType.Yoyo)
                        .SetLink(gameObject);
                    break;
            }
        }

        void OnDestroy()
        {
            if (material != null) Destroy(material);
        }
    }
}
