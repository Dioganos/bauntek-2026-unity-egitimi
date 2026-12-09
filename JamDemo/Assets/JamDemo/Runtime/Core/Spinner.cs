using UnityEngine;

namespace JamDemo
{
    /// <summary>Objeyi sabit hızla döndürür.</summary>
    public class Spinner : MonoBehaviour
    {
        [SerializeField] Vector3 degreesPerSecond = new Vector3(0f, 90f, 0f);
        [SerializeField] Space space = Space.World;

        void Update()
        {
            transform.Rotate(degreesPerSecond * Time.deltaTime, space);
        }
    }
}
