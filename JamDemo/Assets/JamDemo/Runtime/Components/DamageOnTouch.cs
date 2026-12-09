using UnityEngine;

namespace JamDemo
{
    /// <summary>Dokunan objede Health varsa hasar verir.</summary>
    public class DamageOnTouch : MonoBehaviour
    {
        [SerializeField, Min(1)] int damage = 10;

        void OnTriggerEnter(Collider other) => TryDamage(other);
        void OnTriggerStay(Collider other) => TryDamage(other);
        void OnCollisionEnter(Collision collision) => TryDamage(collision.collider);

        void TryDamage(Collider other)
        {
            var health = other.GetComponentInParent<Health>();
            if (health != null) health.TakeDamage(damage);
        }
    }
}
