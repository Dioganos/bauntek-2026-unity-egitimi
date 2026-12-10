using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace JamDemo
{
    /// <summary>
    /// Mouse/dokunma ile ışın atar, vurulan objedeki IClickable'ları çağırır.
    /// Alternatif yol; sahneler Unity'nin EventSystem + PhysicsRaycaster yolunu kullanır.
    /// Tek bileşen, tam kontrol (katman, mesafe, ışın tipi); bedeli UI engellemesinin olmaması.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class ClickRaycaster : MonoBehaviour
    {
        [SerializeField] LayerMask mask = ~0;
        [SerializeField] float maxDistance = 200f;

        Camera cam;
        readonly List<IClickable> buffer = new List<IClickable>();

        void Awake()
        {
            cam = GetComponent<Camera>();
        }

        void Update()
        {
            var pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame) return;

            Ray ray = cam.ScreenPointToRay(pointer.position.ReadValue());
            if (!Physics.Raycast(ray, out RaycastHit hit, maxDistance, mask, QueryTriggerInteraction.Collide)) return;

            hit.collider.GetComponentsInParent(false, buffer);
            foreach (var clickable in buffer) clickable.OnClicked(hit);
        }
    }
}
