using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace JamDemo
{
    /// <summary>
    /// Saydam sıralama vakası. Saydam objeler obje merkezinin kameraya uzaklığına göre arkadan öne çizilir;
    /// cam kutunun içindeki küre merkezden öne geçince kutudan sonra çizilir ve camın önüne çıkmış görünür.
    /// Tuş, içteki objelere Sorting Priority -1 (render queue 2999) verir: kutudan hep önce çizilirler.
    /// </summary>
    public class TransparentSortingDemo : MonoBehaviour
    {
        static readonly int QueueOffsetId = Shader.PropertyToID("_QueueOffset");

        [SerializeField] Renderer[] innerRenderers;
        [SerializeField] Key toggleKey = Key.S;
        [SerializeField] TextMesh statusLabel;
        [SerializeField] bool fixedOrder;

        Material[] materials;

        public bool FixedOrder => fixedOrder;

        void Awake()
        {
            // renderer.material kopya üretir; asset'teki material değişmez.
            materials = new Material[innerRenderers.Length];
            for (int i = 0; i < innerRenderers.Length; i++) materials[i] = innerRenderers[i].material;
            Apply();
        }

        void OnDestroy()
        {
            if (materials == null) return;
            foreach (var mat in materials)
                if (mat != null) Destroy(mat);
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard[toggleKey].wasPressedThisFrame) SetFixed(!fixedOrder);
        }

        public void SetFixed(bool value)
        {
            fixedOrder = value;
            Apply();
        }

        void Apply()
        {
            int offset = fixedOrder ? -1 : 0;
            foreach (var mat in materials)
            {
                mat.SetFloat(QueueOffsetId, offset);
                mat.renderQueue = (int)RenderQueue.Transparent + offset;
            }
            if (statusLabel != null)
                statusLabel.text = fixedOrder ? $"Sorting Priority -1 ({toggleKey})" : $"Sorting Priority 0 ({toggleKey})";
        }
    }
}
