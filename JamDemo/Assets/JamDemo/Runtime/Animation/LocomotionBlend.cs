using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;

namespace JamDemo
{
    /// <summary>
    /// Humanoid Animator'lardaki "Locomotion" 1D Blend Tree'yi Speed parametresiyle sürer.
    /// Yukarı/Aşağı (W/S) hedef hızı kademeli değiştirir, 1/2/3 hedefi Idle/Walk/Run eşiğine koyar.
    /// B: Blend Tree ile doğrudan geçiş (Animator.Play, anında klip değişimi) arasında geçer.
    /// </summary>
    public class LocomotionBlend : MonoBehaviour
    {
        [SerializeField] Animator[] animators = System.Array.Empty<Animator>();
        [SerializeField] string speedParameter = "Speed";
        [SerializeField] string blendState = "Locomotion";
        [SerializeField] string[] directStates = { "Idle", "Walk", "Run" };
        [Tooltip("Blend Tree'deki Walk eşiği; Idle 0, Run 1.")]
        [SerializeField] float walkSpeed = 0.5f;
        [Tooltip("Ok tuşu basılıyken hedef hızın saniyedeki değişimi.")]
        [SerializeField] float keyRate = 0.6f;
        [Tooltip("Animator.SetFloat damping süresi: değer hedefe bu sürede yumuşakça yaklaşır.")]
        [SerializeField] float dampTime = 0.25f;
        [SerializeField] Key toggleKey = Key.B;
        [SerializeField] HintOverlay overlay;

        int speedId;
        int blendStateId;
        int[] directIds;
        float target;
        float speed;
        bool direct;
        int directIndex = -1;
        int shownSpeed = -1;
        bool shownDirect;

        public bool Direct => direct;
        public float Speed => speed;

        void Awake()
        {
            speedId = Animator.StringToHash(speedParameter);
            blendStateId = Animator.StringToHash(blendState);
            directIds = new int[directStates.Length];
            for (int i = 0; i < directStates.Length; i++) directIds[i] = Animator.StringToHash(directStates[i]);
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.digit1Key.wasPressedThisFrame) SetTarget(0);
                if (keyboard.digit2Key.wasPressedThisFrame) SetTarget(1);
                if (keyboard.digit3Key.wasPressedThisFrame) SetTarget(2);
                if (keyboard[toggleKey].wasPressedThisFrame) SetDirect(!direct);

                float axis = 0f;
                if (keyboard.upArrowKey.isPressed || keyboard.wKey.isPressed) axis += 1f;
                if (keyboard.downArrowKey.isPressed || keyboard.sKey.isPressed) axis -= 1f;
                if (axis != 0f) target = Mathf.Clamp01(target + axis * keyRate * Time.deltaTime);
            }

            Step(Time.deltaTime);
        }

        /// <summary>Hedefi verilen hıza koyar (0..1). Değer damping ile yaklaşır.</summary>
        public void SetTargetSpeed(float value) => target = Mathf.Clamp01(value);

        /// <summary>0 Idle, 1 Walk, 2 Run eşiğini hedef yapar.</summary>
        public void SetTarget(int index) => SetTargetSpeed(ThresholdOf(index));

        public void SetDirect(bool value)
        {
            direct = value;
            directIndex = -1;
            if (!direct)
            {
                foreach (var animator in animators)
                    if (animator != null) animator.Play(blendStateId, 0, 0f);
            }
            Step(0f);
        }

        void Step(float dt)
        {
            foreach (var animator in animators)
            {
                if (animator == null) continue;
                // SetFloat'ın damping'li sürümü: değer her karede hedefe doğru yumuşakça kayar.
                if (dt > 0f) animator.SetFloat(speedId, target, dampTime, dt);
                speed = animator.GetFloat(speedId);
            }

            if (direct)
            {
                // Karışım yok: Speed'e en yakın klip, değişince Animator.Play ile anında oynar.
                int nearest = NearestIndex(speed);
                if (nearest != directIndex)
                {
                    directIndex = nearest;
                    foreach (var animator in animators)
                        if (animator != null) animator.Play(directIds[nearest], 0, 0f);
                }
            }

            UpdateStatus();
        }

        float ThresholdOf(int index) => index <= 0 ? 0f : index == 1 ? walkSpeed : 1f;

        int NearestIndex(float value)
        {
            int best = 0;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < directIds.Length; i++)
            {
                float d = Mathf.Abs(value - ThresholdOf(i));
                if (d < bestDistance) { bestDistance = d; best = i; }
            }
            return best;
        }

        void UpdateStatus()
        {
            if (overlay == null) return;
            int rounded = Mathf.RoundToInt(speed * 100f);
            if (rounded == shownSpeed && direct == shownDirect) return;
            shownSpeed = rounded;
            shownDirect = direct;
            // Invariant: Türkçe sistemde de "0.50" yazsın, "0,50" değil.
            overlay.SetStatus((direct ? "Direct" : "Blend Tree") + "   Speed " + (rounded / 100f).ToString("0.00", CultureInfo.InvariantCulture));
        }
    }
}
