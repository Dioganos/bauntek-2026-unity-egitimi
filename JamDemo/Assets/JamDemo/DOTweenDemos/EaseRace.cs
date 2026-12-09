using UnityEngine;
using UnityEngine.InputSystem;

namespace JamDemo.Tweening
{
    /// <summary>Space ile tüm şeritleri aynı anda yeniden başlatır.</summary>
    public class EaseRace : MonoBehaviour
    {
        [SerializeField] EaseLane[] lanes = new EaseLane[0];
        [SerializeField] Key playKey = Key.Space;

        void Start()
        {
            PlayAll();
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard[playKey].wasPressedThisFrame) PlayAll();
        }

        public void PlayAll()
        {
            foreach (var lane in lanes)
            {
                if (lane != null) lane.Play();
            }
        }
    }
}
