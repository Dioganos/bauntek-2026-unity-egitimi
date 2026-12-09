using UnityEngine;
using UnityEngine.InputSystem;

namespace JamDemo
{
    /// <summary>1, 2, 3... tuşlarıyla tüm Animator'ları aynı isimli state'e yumuşak geçişle götürür.</summary>
    public class AnimatorStateKeys : MonoBehaviour
    {
        [SerializeField] Animator[] animators = System.Array.Empty<Animator>();
        [SerializeField] string[] states = { "Idle", "Walk", "Run" };
        [SerializeField] float fadeDuration = 0.25f;
        [SerializeField] HintOverlay overlay;

        int[] stateIds;

        void Awake()
        {
            stateIds = new int[states.Length];
            for (int i = 0; i < states.Length; i++) stateIds[i] = Animator.StringToHash(states[i]);
        }

        void Start()
        {
            if (states.Length > 0 && overlay != null) overlay.SetStatus(states[0]);
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            for (int i = 0; i < stateIds.Length && i < 9; i++)
            {
                if (keyboard[Key.Digit1 + i].wasPressedThisFrame) Play(i);
            }
        }

        public void Play(int index)
        {
            if (index < 0 || index >= stateIds.Length) return;
            foreach (var animator in animators)
            {
                if (animator != null) animator.CrossFadeInFixedTime(stateIds[index], fadeDuration);
            }
            if (overlay != null) overlay.SetStatus(states[index]);
        }
    }
}
