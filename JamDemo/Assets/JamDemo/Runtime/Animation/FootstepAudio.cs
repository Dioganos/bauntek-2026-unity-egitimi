using UnityEngine;

namespace JamDemo
{
    /// <summary>
    /// Animation Event alıcısı: yürüme klibinde ayak yere değdiği karede Footstep çağrılır.
    /// Animator ile aynı GameObject üzerinde olmalı.
    /// </summary>
    public class FootstepAudio : MonoBehaviour
    {
        public const string EventFunction = nameof(Footstep);

        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioClip[] clips = System.Array.Empty<AudioClip>();
        [SerializeField] float volume = 0.8f;

        int last = -1;

        public void Footstep()
        {
            if (audioSource == null || clips.Length == 0) return;
            // Aynı sesi art arda çalma; adımlar daha doğal duyulur.
            int index = clips.Length == 1 ? 0 : (last + Random.Range(1, clips.Length)) % clips.Length;
            last = index;
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(clips[index], volume);
        }
    }
}
