using UnityEngine;
using UnityEngine.Events;

namespace JamDemo
{
    /// <summary>Can tutar; hasar, iyileşme ve ölüm olaylarını yayınlar.</summary>
    public class Health : MonoBehaviour
    {
        [SerializeField, Min(1)] int maxHealth = 100;
        [SerializeField] int currentHealth = 100;
        [Tooltip("Art arda hasar arasında beklenen süre (sn).")]
        [SerializeField, Min(0f)] float invulnerableTime = 0.5f;

        public UnityEvent<int, int> onChanged = new UnityEvent<int, int>();
        public UnityEvent onDamaged = new UnityEvent();
        public UnityEvent onDied = new UnityEvent();

        float lastHitTime = float.NegativeInfinity;

        public int Current => currentHealth;
        public int Max => maxHealth;
        public bool IsDead => currentHealth <= 0;

        void Awake()
        {
            currentHealth = maxHealth;
        }

        public bool TakeDamage(int amount)
        {
            if (amount <= 0 || IsDead) return false;
            if (Application.isPlaying && Time.time - lastHitTime < invulnerableTime) return false;

            lastHitTime = Application.isPlaying ? Time.time : float.NegativeInfinity;
            currentHealth = Mathf.Max(0, currentHealth - amount);
            onDamaged.Invoke();
            onChanged.Invoke(currentHealth, maxHealth);
            if (IsDead) onDied.Invoke();
            return true;
        }

        public void Heal(int amount)
        {
            if (amount <= 0 || IsDead) return;
            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
            onChanged.Invoke(currentHealth, maxHealth);
        }

        public void ResetHealth()
        {
            currentHealth = maxHealth;
            onChanged.Invoke(currentHealth, maxHealth);
        }
    }
}
