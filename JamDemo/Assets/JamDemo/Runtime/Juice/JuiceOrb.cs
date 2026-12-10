using UnityEngine;
using UnityEngine.EventSystems;

namespace JamDemo
{
    /// <summary>Tıklanınca spawner'a toplandığını bildirir.</summary>
    public class JuiceOrb : MonoBehaviour, IPointerClickHandler
    {
        public JuiceSpawner Spawner { get; set; }
        public bool Collected { get; private set; }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (Collected || Spawner == null) return;
            Collected = true;
            var col = GetComponent<Collider>();
            if (col != null) col.enabled = false;
            Spawner.Collect(this);
        }

        public void Flash()
        {
            var flash = GetComponent<HitFlash>();
            if (flash != null) flash.Flash();
        }
    }
}
