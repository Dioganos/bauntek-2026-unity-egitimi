using System;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace JamDemo
{
    /// <summary>1-6 tuşlarıyla Global Volume override'larını açıp kapatır, durumu ekrana yazar.</summary>
    public class PostFxToggles : MonoBehaviour
    {
        [SerializeField] Volume volume;
        [SerializeField] HintOverlay overlay;

        static readonly Type[] Order =
        {
            typeof(Bloom), typeof(Vignette), typeof(ColorAdjustments),
            typeof(Tonemapping), typeof(FilmGrain), typeof(ChromaticAberration)
        };

        static readonly Key[] Keys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6 };

        VolumeComponent[] components;
        readonly StringBuilder builder = new StringBuilder();

        void Start()
        {
            if (volume == null) return;
            // volume.profile çalışma anında kopya üretir; asset'e dokunulmaz.
            var profile = volume.profile;
            components = new VolumeComponent[Order.Length];
            for (int i = 0; i < Order.Length; i++)
            {
                foreach (var component in profile.components)
                {
                    if (component.GetType() == Order[i]) components[i] = component;
                }
            }
            RefreshStatus();
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null || components == null) return;

            bool changed = false;
            for (int i = 0; i < Keys.Length; i++)
            {
                if (!keyboard[Keys[i]].wasPressedThisFrame || components[i] == null) continue;
                components[i].active = !components[i].active;
                changed = true;
            }
            if (keyboard.digit0Key.wasPressedThisFrame)
            {
                volume.enabled = !volume.enabled;
                changed = true;
            }
            if (changed) RefreshStatus();
        }

        void RefreshStatus()
        {
            if (overlay == null) return;
            builder.Clear();
            builder.Append("Global Volume: ").Append(volume.enabled ? "AÇIK" : "KAPALI").Append('\n');
            for (int i = 0; i < Order.Length; i++)
            {
                bool on = components[i] != null && components[i].active;
                builder.Append('[').Append(i + 1).Append("] ").Append(Order[i].Name).Append(": ").Append(on ? "AÇIK" : "kapalı").Append('\n');
            }
            overlay.SetStatus(builder.ToString());
        }
    }
}
