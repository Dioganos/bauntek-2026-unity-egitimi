using UnityEngine;
using UnityEngine.InputSystem;

namespace JamDemo
{
    /// <summary>Tuşla Animator trigger'ı tetikler; ikinci tuş belirli aralıkla otomatik tetiklemeyi aç/kapa yapar.</summary>
    public class AnimatorKeyTrigger : MonoBehaviour
    {
        [SerializeField] Animator animator;
        [SerializeField] string trigger = "Strike";
        [SerializeField] Key key = Key.Space;
        [SerializeField] Key autoKey = Key.A;
        [SerializeField] float autoInterval = 1.4f;
        [SerializeField] HintOverlay overlay;

        int triggerId;
        bool auto;
        float nextAuto;

        void Awake()
        {
            triggerId = Animator.StringToHash(trigger);
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard[key].wasPressedThisFrame) Fire();
                if (keyboard[autoKey].wasPressedThisFrame)
                {
                    auto = !auto;
                    nextAuto = Time.time;
                    if (overlay != null) overlay.SetStatus(auto ? "Otomatik: açık" : string.Empty);
                }
            }

            if (auto && Time.time >= nextAuto)
            {
                nextAuto = Time.time + autoInterval;
                Fire();
            }
        }

        public void Fire()
        {
            if (animator != null) animator.SetTrigger(triggerId);
        }
    }
}
