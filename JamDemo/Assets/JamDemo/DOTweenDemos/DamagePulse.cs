using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace JamDemo.Tweening
{
    /// <summary>Hasar anında kırmızı vignette volume'unun weight değerini DOTween ile 0→1→0 sürer.</summary>
    public class DamagePulse : MonoBehaviour
    {
        [SerializeField] Volume damageVolume;
        [SerializeField] Key key = Key.H;
        [SerializeField] float inDuration = 0.06f;
        [SerializeField] float outDuration = 0.45f;

        Sequence pulse;

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard[key].wasPressedThisFrame) Play();
        }

        public void Play()
        {
            if (damageVolume == null) return;
            pulse?.Kill();
            pulse = DOTween.Sequence().SetLink(gameObject)
                .Append(DOTween.To(() => damageVolume.weight, w => damageVolume.weight = w, 1f, inDuration).SetEase(Ease.OutQuad))
                .Append(DOTween.To(() => damageVolume.weight, w => damageVolume.weight = w, 0f, outDuration).SetEase(Ease.InQuad));
        }
    }
}
