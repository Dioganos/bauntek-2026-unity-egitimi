using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace JamDemo
{
    /// <summary>Alanda sabit sayıda orb tutar; toplanınca açık juice katmanlarını oynatır.</summary>
    public class JuiceSpawner : MonoBehaviour
    {
        [SerializeField] JuiceOrb orbPrefab;
        [SerializeField, Min(1)] int count = 7;
        [SerializeField] Vector2 areaSize = new Vector2(12f, 6f);
        [SerializeField, Min(0f)] float respawnDelay = 0.6f;

        [Header("Referanslar")]
        [SerializeField] JuiceSettings settings;
        [SerializeField] ScoreCounter score;
        [SerializeField] ParticleSystem burst;
        [SerializeField] CameraShake cameraShake;

        public event Action<JuiceOrb> OrbSpawned;
        public event Action<JuiceOrb> OrbCollected;

        readonly List<JuiceOrb> activeOrbs = new List<JuiceOrb>();
        public IReadOnlyList<JuiceOrb> ActiveOrbs => activeOrbs;

        void Start()
        {
            for (int i = 0; i < count; i++) Spawn();
        }

        void Spawn()
        {
            if (orbPrefab == null) return;
            Vector3 local = new Vector3(
                UnityEngine.Random.Range(-areaSize.x, areaSize.x) * 0.5f,
                0f,
                UnityEngine.Random.Range(-areaSize.y, areaSize.y) * 0.5f);
            var orb = Instantiate(orbPrefab, transform.TransformPoint(local), Quaternion.identity, transform);
            orb.name = orbPrefab.name;
            orb.Spawner = this;
            activeOrbs.Add(orb);
            OrbSpawned?.Invoke(orb);
        }

        public void Collect(JuiceOrb orb)
        {
            if (!activeOrbs.Remove(orb)) return;
            if (score != null) score.Add(1);

            bool flash = settings != null && settings.HitFlash;
            if (flash) orb.Flash();
            if (settings != null && settings.Particles && burst != null)
            {
                burst.transform.position = orb.transform.position;
                burst.Emit(30);
            }
            if (settings != null && settings.CameraShake && cameraShake != null) cameraShake.AddTrauma(0.45f);

            OrbCollected?.Invoke(orb);

            // Tween katmanı açıksa yok etme işini o yapar (küçülme animasyonundan sonra).
            bool tweenHandles = settings != null && settings.Tweens && settings.TweenLayerAvailable;
            if (!tweenHandles) Destroy(orb.gameObject, flash ? 0.08f : 0f);

            StartCoroutine(RespawnLater());
        }

        IEnumerator RespawnLater()
        {
            yield return new WaitForSeconds(respawnDelay);
            Spawn();
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(Vector3.zero, new Vector3(areaSize.x, 0.1f, areaSize.y));
        }
    }
}
