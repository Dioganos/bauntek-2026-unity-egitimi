using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace JamDemo
{
    /// <summary>ESC (veya gamepad Select) ile menü sahnesine döner.</summary>
    public class BackToMenu : MonoBehaviour
    {
        [SerializeField] string menuScene = "00_Menu";

        void Update()
        {
            var keyboard = Keyboard.current;
            var gamepad = Gamepad.current;
            bool pressed = (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                           || (gamepad != null && gamepad.selectButton.wasPressedThisFrame);
            if (!pressed) return;

            Time.timeScale = 1f;
            SceneManager.LoadScene(menuScene);
        }
    }
}
