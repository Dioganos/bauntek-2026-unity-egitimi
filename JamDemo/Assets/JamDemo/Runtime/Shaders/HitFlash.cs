using UnityEngine;
using UnityEngine.EventSystems;

namespace JamDemo
{
    /// <summary>JamDemo/HitFlash shader'ının _FlashAmount değerini 1'den 0'a söndürür.</summary>
    [RequireComponent(typeof(Renderer))]
    public class HitFlash : MonoBehaviour, IPointerClickHandler
    {
        static readonly int FlashId = Shader.PropertyToID("_FlashAmount");

        [SerializeField, Min(0.01f)] float duration = 0.15f;
        [SerializeField] bool flashOnClick = true;

        Renderer rend;
        MaterialPropertyBlock block;
        float remaining;

        void Awake()
        {
            rend = GetComponent<Renderer>();
            block = new MaterialPropertyBlock();
        }

        public void Flash()
        {
            remaining = duration;
            Apply(1f);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (flashOnClick) Flash();
        }

        void Update()
        {
            if (remaining <= 0f) return;
            remaining -= Time.deltaTime;
            Apply(Mathf.Clamp01(remaining / duration));
        }

        void Apply(float value)
        {
            rend.GetPropertyBlock(block);
            block.SetFloat(FlashId, value);
            rend.SetPropertyBlock(block);
        }
    }
}
