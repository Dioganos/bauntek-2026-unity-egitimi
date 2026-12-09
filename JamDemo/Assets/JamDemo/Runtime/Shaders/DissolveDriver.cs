using UnityEngine;
using UnityEngine.InputSystem;

namespace JamDemo
{
    /// <summary>_Dissolve değerini sürer: otomatik ileri-geri ya da tuşla tek sefer.</summary>
    [RequireComponent(typeof(Renderer))]
    public class DissolveDriver : MonoBehaviour
    {
        static readonly int DissolveId = Shader.PropertyToID("_Dissolve");

        [SerializeField] bool auto = true;
        [SerializeField, Min(0.1f)] float cycleSeconds = 3f;
        [SerializeField] Key playKey = Key.D;
        [SerializeField] Key autoKey = Key.A;

        Renderer rend;
        MaterialPropertyBlock block;
        float oneShotTime = -1f;

        void Awake()
        {
            rend = GetComponent<Renderer>();
            block = new MaterialPropertyBlock();
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard[playKey].wasPressedThisFrame)
                {
                    auto = false;
                    oneShotTime = 0f;
                }
                if (keyboard[autoKey].wasPressedThisFrame) auto = true;
            }

            float amount = 0f;
            if (auto)
            {
                amount = Mathf.SmoothStep(0f, 1f, Mathf.PingPong(Time.time / (cycleSeconds * 0.5f), 1f));
            }
            else if (oneShotTime >= 0f)
            {
                oneShotTime += Time.deltaTime;
                float t = oneShotTime / cycleSeconds;
                amount = Mathf.SmoothStep(0f, 1f, Mathf.PingPong(t * 2f, 1f));
                if (t >= 1f) oneShotTime = -1f;
            }

            rend.GetPropertyBlock(block);
            block.SetFloat(DissolveId, amount);
            rend.SetPropertyBlock(block);
        }
    }
}
