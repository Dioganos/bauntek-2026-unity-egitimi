using System;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace JamDemo
{
    /// <summary>Juice katmanlarını tutar. J hepsini, 1-5 tek tek açar/kapatır.</summary>
    public class JuiceSettings : MonoBehaviour
    {
        [SerializeField] bool tweens;
        [SerializeField] bool cameraShake;
        [SerializeField] bool hitFlash;
        [SerializeField] bool particles;
        [SerializeField] bool postProcess;

        [Header("Referanslar")]
        [SerializeField] Volume postVolume;
        [SerializeField] Camera targetCamera;
        [SerializeField] ParticleSystem ambientParticles;
        [SerializeField] HintOverlay overlay;

        public event Action Changed;

        public bool Tweens => tweens;
        public bool CameraShake => cameraShake;
        public bool HitFlash => hitFlash;
        public bool Particles => particles;
        public bool PostProcess => postProcess;

        /// <summary>DOTween katmanı sahnede çalışıyorsa true olur.</summary>
        public bool TweenLayerAvailable { get; set; }

        readonly StringBuilder builder = new StringBuilder();

        void Start()
        {
            Apply();
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            var gamepad = Gamepad.current;
            if (keyboard == null && gamepad == null) return;

            bool changed = false;
            if ((keyboard != null && keyboard.jKey.wasPressedThisFrame) || (gamepad != null && gamepad.buttonNorth.wasPressedThisFrame))
            {
                bool anyOn = tweens || cameraShake || hitFlash || particles || postProcess;
                tweens = cameraShake = hitFlash = particles = postProcess = !anyOn;
                changed = true;
            }
            if (keyboard != null)
            {
                if (keyboard.digit1Key.wasPressedThisFrame) { tweens = !tweens; changed = true; }
                if (keyboard.digit2Key.wasPressedThisFrame) { cameraShake = !cameraShake; changed = true; }
                if (keyboard.digit3Key.wasPressedThisFrame) { hitFlash = !hitFlash; changed = true; }
                if (keyboard.digit4Key.wasPressedThisFrame) { particles = !particles; changed = true; }
                if (keyboard.digit5Key.wasPressedThisFrame) { postProcess = !postProcess; changed = true; }
            }
            if (changed) Apply();
        }

        void Apply()
        {
            if (postVolume != null) postVolume.enabled = postProcess;
            if (targetCamera != null) targetCamera.GetUniversalAdditionalCameraData().renderPostProcessing = postProcess;
            if (ambientParticles != null)
            {
                if (particles) ambientParticles.Play();
                else ambientParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
            Changed?.Invoke();
            RefreshStatus();
        }

        void RefreshStatus()
        {
            if (overlay == null) return;
            bool all = tweens && cameraShake && hitFlash && particles && postProcess;
            builder.Clear();
            builder.Append("JUICE: ").Append(all ? "AÇIK" : (tweens || cameraShake || hitFlash || particles || postProcess) ? "KISMİ" : "KAPALI").Append('\n');
            Line(1, "Tween (DOTween)", tweens, TweenLayerAvailable ? null : "DOTween yok");
            Line(2, "Kamera sarsıntısı", cameraShake, null);
            Line(3, "Hit flash shader", hitFlash, null);
            Line(4, "Particle System", particles, null);
            Line(5, "Post-process", postProcess, null);
            overlay.SetStatus(builder.ToString());
        }

        void Line(int key, string name, bool on, string note)
        {
            builder.Append('[').Append(key).Append("] ").Append(name).Append(": ").Append(on ? "AÇIK" : "kapalı");
            if (note != null) builder.Append("  (").Append(note).Append(')');
            builder.Append('\n');
        }
    }
}
