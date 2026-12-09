using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

namespace JamDemo.Tweening
{
    /// <summary>06 sahnesinin tween katmanı: doğuş pop, idle süzülme, toplanınca küçülme, skor punch.</summary>
    public class JuiceTweenLayer : MonoBehaviour
    {
        [SerializeField] JuiceSettings settings;
        [SerializeField] JuiceSpawner spawner;
        [SerializeField] JuiceHud hud;
        [SerializeField] ScoreCounter score;

        void Awake()
        {
            if (settings != null) settings.TweenLayerAvailable = true;
        }

        void OnEnable()
        {
            if (spawner != null)
            {
                spawner.OrbSpawned += OnSpawned;
                spawner.OrbCollected += OnCollected;
            }
            if (settings != null) settings.Changed += OnSettingsChanged;
            if (score != null) score.onScoreChanged.AddListener(OnScoreChanged);
        }

        void OnDisable()
        {
            if (spawner != null)
            {
                spawner.OrbSpawned -= OnSpawned;
                spawner.OrbCollected -= OnCollected;
            }
            if (settings != null) settings.Changed -= OnSettingsChanged;
            if (score != null) score.onScoreChanged.RemoveListener(OnScoreChanged);
        }

        bool Active => settings != null && settings.Tweens;

        void OnSpawned(JuiceOrb orb)
        {
            if (!Active) return;
            orb.transform.localScale = Vector3.zero;
            orb.transform.DOScale(Vector3.one, 0.35f).SetEase(Ease.OutBack).SetLink(orb.gameObject);
            StartIdle(orb);
        }

        void StartIdle(JuiceOrb orb)
        {
            Transform t = orb.transform;
            float baseY = t.localPosition.y;
            t.DOLocalMoveY(baseY + 0.25f, 0.8f + Random.value * 0.4f)
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(orb.gameObject).SetId(orb);
            t.DOLocalRotate(new Vector3(0f, 360f, 0f), 3f, RotateMode.FastBeyond360)
                .SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart).SetLink(orb.gameObject).SetId(orb);
        }

        void OnCollected(JuiceOrb orb)
        {
            if (!Active) return;
            DOTween.Kill(orb);
            orb.transform.DOKill();
            GameObject go = orb.gameObject;
            DOTween.Sequence().SetLink(go)
                .Append(orb.transform.DOScale(Vector3.one * 1.4f, 0.08f).SetEase(Ease.OutQuad))
                .Append(orb.transform.DOScale(Vector3.zero, 0.2f).SetEase(Ease.InBack))
                .Join(orb.transform.DOMoveY(orb.transform.position.y + 0.8f, 0.2f))
                .OnComplete(() => Destroy(go));
        }

        void OnScoreChanged(int value)
        {
            if (!Active || hud == null || hud.ScoreElement == null) return;
            VisualElement label = hud.ScoreElement;
            DOTween.Kill(label);
            float s = 1f;
            DOTween.To(() => s, v => { s = v; label.style.scale = new Scale(new Vector2(v, v)); }, 1.5f, 0.08f)
                .SetEase(Ease.OutQuad)
                .SetLoops(2, LoopType.Yoyo)
                .SetTarget(label)
                .SetLink(gameObject);
        }

        void OnSettingsChanged()
        {
            if (spawner == null) return;
            foreach (var orb in spawner.ActiveOrbs)
            {
                if (orb == null) continue;
                DOTween.Kill(orb);
                orb.transform.DOKill();
                orb.transform.localScale = Vector3.one;
                orb.transform.localRotation = Quaternion.identity;
                if (Active) StartIdle(orb);
            }
        }
    }
}
