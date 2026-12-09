using UnityEngine;

namespace JamDemo
{
    /// <summary>3B yazının her zaman kameraya bakmasını sağlar.</summary>
    public class WorldLabel : MonoBehaviour
    {
        Camera cam;

        void LateUpdate()
        {
            if (cam == null) cam = Camera.main;
            if (cam == null) return;
            transform.rotation = cam.transform.rotation;
        }
    }
}
