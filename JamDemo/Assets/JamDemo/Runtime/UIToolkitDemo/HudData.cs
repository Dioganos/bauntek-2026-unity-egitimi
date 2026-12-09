using System;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;

namespace JamDemo
{
    /// <summary>
    /// Runtime data binding kaynağı. Hud.uxml'deki "Data Binding" paneli bu asset'e bağlı:
    /// Label'ların text'i Health ve Score'u kod yazmadan gösterir (UI Builder > Inspector > Bindings).
    /// Değerler kaydedilmez; her oturumda HudController doldurur.
    /// </summary>
    [CreateAssetMenu(menuName = "Jam Demo/HUD Data", fileName = "HudData")]
    public class HudData : ScriptableObject, INotifyBindablePropertyChanged
    {
        [NonSerialized] int health;
        [NonSerialized] int score;

        public event EventHandler<BindablePropertyChangedEventArgs> propertyChanged;

        [CreateProperty]
        public int Health
        {
            get => health;
            set
            {
                if (health == value) return;
                health = value;
                Notify(nameof(Health));
            }
        }

        [CreateProperty]
        public int Score
        {
            get => score;
            set
            {
                if (score == value) return;
                score = value;
                Notify(nameof(Score));
            }
        }

        void Notify(string property)
        {
            propertyChanged?.Invoke(this, new BindablePropertyChangedEventArgs(property));
        }
    }
}
