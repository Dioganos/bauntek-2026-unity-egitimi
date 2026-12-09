using DG.Tweening;
using UnityEngine;

namespace JamDemo.Tweening
{
    /// <summary>Kısa kamera sarsıntısı (DOShakePosition). UnityEvent'ten Shake() ile çağrılır.</summary>
    public class CameraPunch : MonoBehaviour
    {
        [SerializeField] float duration = 0.25f;
        [SerializeField] float strength = 0.18f;
        [SerializeField] int vibrato = 25;

        Vector3 startPosition;

        void Awake()
        {
            startPosition = transform.localPosition;
        }

        public void Shake()
        {
            transform.DOKill(true);
            transform.localPosition = startPosition;
            transform.DOShakePosition(duration, strength, vibrato).SetLink(gameObject);
        }
    }
}
