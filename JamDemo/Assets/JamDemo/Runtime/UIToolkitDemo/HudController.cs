using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace JamDemo
{
    /// <summary>Hud.uxml'i Health ve ScoreCounter'a bağlar: can barı, skor, toast, duraklatma.</summary>
    [RequireComponent(typeof(UIDocument))]
    public class HudController : MonoBehaviour
    {
        [SerializeField] Health health;
        [SerializeField] ScoreCounter score;
        [Tooltip("Data binding kaynağı. Hud.uxml'deki bağlı Label'lar bunu kod yazmadan gösterir.")]
        [SerializeField] HudData data;
        [SerializeField] string menuScene = "00_Menu";
        [SerializeField, Range(0f, 1f)] float lowHealthRatio = 0.3f;
        [SerializeField, Min(100)] long toastDurationMs = 1200;

        VisualElement healthFill;
        Label scoreLabel;
        Label toast;
        VisualElement pauseLayer;
        IVisualElementScheduledItem hideToast;
        bool paused;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            healthFill = root.Q<VisualElement>("health-fill");
            scoreLabel = root.Q<Label>("score");
            toast = root.Q<Label>("toast");
            pauseLayer = root.Q<VisualElement>("pause");

            var resume = root.Q<Button>("resume");
            if (resume != null) resume.clicked += () => SetPaused(false);
            var menu = root.Q<Button>("menu");
            if (menu != null) menu.clicked += GoToMenu;

            if (health != null)
            {
                health.onChanged.AddListener(OnHealthChanged);
                health.onDied.AddListener(OnDied);
            }
            if (score != null) score.onScoreChanged.AddListener(OnScoreChanged);

            if (health != null) OnHealthChanged(health.Current, health.Max);
            if (score != null) OnScoreChanged(score.Score);
        }

        void OnDisable()
        {
            if (health != null)
            {
                health.onChanged.RemoveListener(OnHealthChanged);
                health.onDied.RemoveListener(OnDied);
            }
            if (score != null) score.onScoreChanged.RemoveListener(OnScoreChanged);
            Time.timeScale = 1f;
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            var gamepad = Gamepad.current;
            bool toggle = (keyboard != null && keyboard.pKey.wasPressedThisFrame)
                          || (gamepad != null && gamepad.startButton.wasPressedThisFrame);
            if (toggle) SetPaused(!paused);
        }

        void OnHealthChanged(int current, int max)
        {
            if (data != null) data.Health = current;
            if (healthFill == null) return;
            float ratio = max > 0 ? (float)current / max : 0f;
            healthFill.style.width = Length.Percent(ratio * 100f);
            healthFill.EnableInClassList("health__fill--low", ratio <= lowHealthRatio);
        }

        void OnScoreChanged(int value)
        {
            if (scoreLabel != null) scoreLabel.text = value.ToString();
            // Bağlı Label'ı değil kaynağı güncelle; metni binding yazar.
            if (data != null) data.Score = value;
        }

        void OnDied() => ShowToast("Can bitti  (H: doldur)");

        public void ShowToast(string message)
        {
            if (toast == null) return;
            toast.text = message;
            toast.AddToClassList("toast--visible");
            hideToast?.Pause();
            hideToast = toast.schedule.Execute(() => toast.RemoveFromClassList("toast--visible")).StartingIn(toastDurationMs);
        }

        void SetPaused(bool value)
        {
            paused = value;
            Time.timeScale = paused ? 0f : 1f;
            pauseLayer?.EnableInClassList("pause--visible", paused);
        }

        void GoToMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(menuScene);
        }
    }
}
