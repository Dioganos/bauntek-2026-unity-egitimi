using UnityEngine;

namespace JamDemo
{
    /// <summary>Tıklanınca spawner'a toplandığını bildirir.</summary>
    public class JuiceOrb : MonoBehaviour, IClickable
    {
        public JuiceSpawner Spawner { get; set; }
        public bool Collected { get; private set; }

        public void OnClicked(RaycastHit hit)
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
