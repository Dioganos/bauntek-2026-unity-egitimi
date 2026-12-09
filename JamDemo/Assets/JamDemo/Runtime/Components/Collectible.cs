using UnityEngine;
using UnityEngine.Events;

namespace JamDemo
{
    /// <summary>Etiketli obje dokununca onCollected tetikler ve kendini yok eder.</summary>
    public class Collectible : MonoBehaviour
    {
        [SerializeField] string collectorTag = "Player";

        public UnityEvent onCollected = new UnityEvent();

        bool collected;

        void OnTriggerEnter(Collider other)
        {
            if (collected || !other.CompareTag(collectorTag)) return;
            collected = true;
            onCollected.Invoke();
            Destroy(gameObject);
        }
    }
}
