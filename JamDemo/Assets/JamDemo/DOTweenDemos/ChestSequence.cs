using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace JamDemo.Tweening
{
    /// <summary>Sequence ile sandık açılışı: hazırlık, açılma, zıplama, ödül.</summary>
    public class ChestSequence : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] Transform lidPivot;
        [SerializeField] Transform reward;
        [SerializeField] Key key = Key.Digit4;
        [SerializeField] float openAngle = 110f;

        Vector3 startPosition;
        Vector3 rewardStart;
        Sequence sequence;

        void Awake()
        {
            startPosition = transform.position;
            if (reward != null)
            {
                rewardStart = reward.localPosition;
                reward.localScale = Vector3.zero;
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
            sequence?.Kill();
            ResetPose();

            sequence = DOTween.Sequence().SetLink(gameObject);

            // 1) Hazırlık: ezil + titre
            sequence.Append(transform.DOScale(new Vector3(1.15f, 0.8f, 1.15f), 0.25f).SetEase(Ease.OutQuad));
            sequence.Join(transform.DOShakeRotation(0.25f, new Vector3(0f, 0f, 8f), 20));

            // 2) Açılma: esne + kapak açıl
            sequence.Append(transform.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack));
            if (lidPivot != null)
                sequence.Join(lidPivot.DOLocalRotate(new Vector3(openAngle, 0f, 0f), 0.35f).SetEase(Ease.OutBack));

            // 3) Zıplama + ödül
            sequence.Append(transform.DOJump(startPosition, 0.8f, 1, 0.45f));
            if (reward != null)
            {
                sequence.Join(reward.DOScale(Vector3.one, 0.35f).SetEase(Ease.OutBack));
                sequence.Join(reward.DOLocalMoveY(rewardStart.y + 1.6f, 0.5f).SetEase(Ease.OutCubic));
                sequence.Append(reward.DOLocalRotate(new Vector3(0f, 360f, 0f), 1f, RotateMode.FastBeyond360).SetEase(Ease.Linear));
            }
        }

        void ResetPose()
        {
            transform.position = startPosition;
            transform.localScale = Vector3.one;
            transform.localRotation = Quaternion.identity;
            if (lidPivot != null) lidPivot.localRotation = Quaternion.identity;
            if (reward != null)
            {
                reward.localPosition = rewardStart;
                reward.localScale = Vector3.zero;
                reward.localRotation = Quaternion.identity;
            }
        }
    }
}
