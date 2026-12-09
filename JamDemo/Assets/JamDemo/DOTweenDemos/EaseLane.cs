using DG.Tweening;
using UnityEngine;

namespace JamDemo.Tweening
{
    /// <summary>Tek bir küpü seçili ease ile sabit mesafe götürür.</summary>
    public class EaseLane : MonoBehaviour
    {
        [SerializeField] Ease ease = Ease.Linear;
        [SerializeField] float distance = 8f;
        [SerializeField, Min(0.1f)] float duration = 1.5f;

        Vector3 start;

        void Awake()
        {
            start = transform.localPosition;
        }

        public void Play()
        {
            transform.DOKill();
            transform.localPosition = start;
            transform.DOLocalMoveX(start.x + distance, duration)
                .SetEase(ease)
                .SetLink(gameObject);
        }
    }
}
