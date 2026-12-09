using UnityEngine;

namespace JamDemo
{
    /// <summary>Kapı panelini açık/kapalı konuma kaydırır. Open/Close UnityEvent'ten çağrılır.</summary>
    public class Door : MonoBehaviour
    {
        [SerializeField] Transform panel;
        [SerializeField] Vector3 openOffset = new Vector3(0f, 3f, 0f);
        [SerializeField, Min(0.1f)] float speed = 4f;

        Vector3 closedPosition;
        bool isOpen;

        public bool IsOpen => isOpen;

        void Awake()
        {
            if (panel == null) panel = transform;
            closedPosition = panel.localPosition;
        }

        public void Open() => isOpen = true;
        public void Close() => isOpen = false;
        public void Toggle() => isOpen = !isOpen;

        void Update()
        {
            Vector3 target = isOpen ? closedPosition + openOffset : closedPosition;
            panel.localPosition = Vector3.MoveTowards(panel.localPosition, target, speed * Time.deltaTime);
        }
    }
}
