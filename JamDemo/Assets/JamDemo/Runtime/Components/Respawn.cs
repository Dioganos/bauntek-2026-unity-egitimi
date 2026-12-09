using UnityEngine;

namespace JamDemo
{
    /// <summary>Oyuncuyu doğma noktasına ışınlar ve canını doldurur.</summary>
    public class Respawn : MonoBehaviour
    {
        [SerializeField] Transform spawnPoint;
        [SerializeField] Health health;

        public void DoRespawn()
        {
            var controller = GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;
            if (spawnPoint != null) transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
            if (controller != null) controller.enabled = true;
            if (health != null) health.ResetHealth();
        }
    }
}
