using UnityEngine;
using UnityEngine.Events;

namespace JamDemo
{
    /// <summary>
    /// Animation Event alıcısı: çekiç klibindeki vuruş karesi OnHammerHit'i çağırır.
    /// Ses + parçacık burada; kamera sarsıntısı gibi ekler onImpact'e bağlanır.
    /// Animator ile aynı GameObject üzerinde olmalı (event'ler oraya gönderilir).
    /// </summary>
    public class HammerImpact : MonoBehaviour
    {
        public const string EventFunction = nameof(OnHammerHit);

        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioClip hitClip;
        [SerializeField] ParticleSystem burst;
        [SerializeField] int burstCount = 40;
        public UnityEvent onImpact = new UnityEvent();

        public void OnHammerHit()
        {
            if (audioSource != null && hitClip != null)
            {
                audioSource.pitch = Random.Range(0.92f, 1.08f);
                audioSource.PlayOneShot(hitClip);
            }
            if (burst != null) burst.Emit(burstCount);
            onImpact.Invoke();
        }
    }
}
