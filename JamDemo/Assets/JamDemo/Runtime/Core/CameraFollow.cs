using UnityEngine;

namespace JamDemo
{
    /// <summary>Hedefi sabit bir ofsetle yumuşak takip eder.</summary>
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] Vector3 offset = new Vector3(0f, 10f, -8f);
        [SerializeField, Min(0f)] float smoothing = 8f;

        void LateUpdate()
        {
            if (target == null) return;
            Vector3 desired = target.position + offset;
            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-smoothing * Time.deltaTime));
        }
    }
}
