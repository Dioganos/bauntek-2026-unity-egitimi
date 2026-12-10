using UnityEngine;

namespace JamDemo
{
    /// <summary>
    /// Animation Event alıcısı: yürüme klibinde ayak yere değdiği karede Footstep çağrılır.
    /// Animator ile aynı GameObject üzerinde olmalı.
    /// Blend Tree'de karışan her klip kendi event'ini gönderir; yalnız baskın klibin (ağırlık > minWeight) sesi çalar.
    /// </summary>
    public class FootstepAudio : MonoBehaviour
    {
        public const string EventFunction = nameof(Footstep);

        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioClip[] clips = System.Array.Empty<AudioClip>();
        [SerializeField] float volume = 0.8f;
        [Tooltip("Klip ağırlığı bunun üstündeyse ses çalar. 0.5: iki klip karışırken yalnız baskın olan.")]
        [SerializeField, Range(0f, 1f)] float minWeight = 0.5f;

        int last = -1;

        public void Footstep(AnimationEvent evt)
        {
            if (audioSource == null || clips.Length == 0) return;
            // Animator'dan gelen event klip ağırlığını taşır; Walk+Run karışımında çift ses çalmasın.
            if (evt != null && evt.isFiredByAnimator && evt.animatorClipInfo.weight <= minWeight) return;
            // Aynı sesi art arda çalma; adımlar daha doğal duyulur.
            int index = clips.Length == 1 ? 0 : (last + Random.Range(1, clips.Length)) % clips.Length;
            last = index;
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(clips[index], volume);
        }
    }
}
