using UnityEngine;
using UnityEngine.InputSystem;

namespace JamDemo
{
    /// <summary>Demo tuşları: H hasar, K puan. HUD'u koddan beslemek için.</summary>
    public class HudDebugKeys : MonoBehaviour
    {
        [SerializeField] Health health;
        [SerializeField] ScoreCounter score;
        [SerializeField] HudController hud;
        [SerializeField, Min(1)] int damage = 15;
        [SerializeField, Min(1)] int points = 10;

        void Update()
        {
            if (Time.timeScale == 0f) return;
            var keyboard = Keyboard.current;
            var gamepad = Gamepad.current;

            bool hit = (keyboard != null && keyboard.hKey.wasPressedThisFrame)
                       || (gamepad != null && gamepad.buttonEast.wasPressedThisFrame);
            bool gain = (keyboard != null && keyboard.kKey.wasPressedThisFrame)
                        || (gamepad != null && gamepad.buttonSouth.wasPressedThisFrame);

            if (hit && health != null)
            {
                if (health.IsDead)
                {
                    health.ResetHealth();
                    if (hud != null) hud.ShowToast("Can doldu");
                }
                else if (health.TakeDamage(damage) && !health.IsDead && hud != null)
                {
                    hud.ShowToast($"-{damage} can");
                }
            }

            if (gain && score != null)
            {
                score.Add(points);
                if (hud != null) hud.ShowToast($"+{points}");
            }
        }
    }
}
