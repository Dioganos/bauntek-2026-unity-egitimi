using UnityEngine;

namespace JamDemo
{
    /// <summary>Trauma tabanlı kamera sarsıntısı (Perlin noise).</summary>
    public class CameraShake : MonoBehaviour
    {
        [SerializeField] float maxOffset = 0.35f;
        [SerializeField] float maxRoll = 3f;
        [SerializeField] float frequency = 25f;
        [SerializeField] float decayPerSecond = 1.6f;

        Vector3 basePosition;
        Quaternion baseRotation;
        float trauma;

        void Awake()
        {
            basePosition = transform.localPosition;
            baseRotation = transform.localRotation;
        }

        public void AddTrauma(float amount)
        {
            trauma = Mathf.Clamp01(trauma + amount);
        }

        void LateUpdate()
        {
            if (trauma <= 0f)
            {
                transform.localPosition = basePosition;
                transform.localRotation = baseRotation;
                return;
            }

            float shake = trauma * trauma;
            float t = Time.time * frequency;
            Vector3 offset = new Vector3(
                Mathf.PerlinNoise(t, 0.1f) * 2f - 1f,
                Mathf.PerlinNoise(0.2f, t) * 2f - 1f,
                0f) * (maxOffset * shake);
            float roll = (Mathf.PerlinNoise(t, t) * 2f - 1f) * maxRoll * shake;

            transform.localPosition = basePosition + offset;
            transform.localRotation = baseRotation * Quaternion.Euler(0f, 0f, roll);
            trauma = Mathf.Max(0f, trauma - decayPerSecond * Time.deltaTime);
        }
    }
}
