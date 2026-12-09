using UnityEngine;
using UnityEngine.Events;

namespace JamDemo
{
    /// <summary>Etiketli obje üstüne basınca onPressed, ayrılınca onReleased tetikler.</summary>
    public class PressurePlate : MonoBehaviour
    {
        [SerializeField] string activatorTag = "Player";
        [SerializeField] Transform plateVisual;
        [SerializeField] float pressedDepth = 0.08f;

        public UnityEvent onPressed = new UnityEvent();
        public UnityEvent onReleased = new UnityEvent();

        int occupants;
        Vector3 visualStart;

        void Awake()
        {
            if (plateVisual != null) visualStart = plateVisual.localPosition;
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag(activatorTag)) return;
            occupants++;
            if (occupants == 1)
            {
                SetVisual(true);
                onPressed.Invoke();
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag(activatorTag)) return;
            occupants = Mathf.Max(0, occupants - 1);
            if (occupants == 0)
            {
                SetVisual(false);
                onReleased.Invoke();
            }
        }

        void SetVisual(bool pressed)
        {
            if (plateVisual == null) return;
            plateVisual.localPosition = visualStart + (pressed ? Vector3.down * pressedDepth : Vector3.zero);
        }
    }
}
