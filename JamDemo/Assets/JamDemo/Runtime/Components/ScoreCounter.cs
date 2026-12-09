using UnityEngine;
using UnityEngine.Events;

namespace JamDemo
{
    /// <summary>Skoru tutar ve değişince onScoreChanged yayınlar.</summary>
    public class ScoreCounter : MonoBehaviour
    {
        [SerializeField] int score;

        public UnityEvent<int> onScoreChanged = new UnityEvent<int>();

        public int Score => score;

        public void Add(int amount)
        {
            score += amount;
            onScoreChanged.Invoke(score);
        }

        public void ResetScore()
        {
            score = 0;
            onScoreChanged.Invoke(score);
        }
    }
}
