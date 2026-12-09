using UnityEngine;

namespace JamDemo
{
    /// <summary>Başlangıç noktası ile ofset arasında gidip gelir.</summary>
    public class EnemyPatrol : MonoBehaviour
    {
        [SerializeField] Vector3 patrolOffset = new Vector3(4f, 0f, 0f);
        [SerializeField, Min(0.1f)] float speed = 2f;

        Vector3 start;
        Rigidbody body;

        void Awake()
        {
            start = transform.position;
            body = GetComponent<Rigidbody>();
        }

        void FixedUpdate()
        {
            float distance = patrolOffset.magnitude;
            if (distance < 0.001f) return;

            float t = Mathf.PingPong(Time.time * speed, distance) / distance;
            Vector3 target = Vector3.Lerp(start, start + patrolOffset, t);
            if (body != null) body.MovePosition(target);
            else transform.position = target;
        }
    }
}
