using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

namespace JamDemo.Tweening
{
    /// <summary>SetLink: obje yok edilince sonsuz tween'i de ölür. Aktif tween sayısı ekranda.</summary>
    public class SetLinkDemo : MonoBehaviour
    {
        [SerializeField] Key key = Key.Digit6;
        [SerializeField] Material sphereMaterial;
        [SerializeField, Min(0.1f)] float lifetime = 2f;
        [SerializeField] HintOverlay overlay;

        int lastCount = -1;

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard[key].wasPressedThisFrame) SpawnLinked();

            int count = DOTween.TotalPlayingTweens();
            if (count != lastCount && overlay != null)
            {
                lastCount = count;
                overlay.SetStatus($"Aktif tween: {count}");
            }
        }

        void SpawnLinked()
        {
            var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = "LinkedSphere";
            sphere.transform.SetParent(transform, false);
            sphere.transform.localPosition = new Vector3(Random.Range(-0.8f, 0.8f), 0.5f, Random.Range(-0.8f, 0.8f));
            sphere.transform.localScale = Vector3.one * 0.6f;
            if (sphereMaterial != null) sphere.GetComponent<Renderer>().sharedMaterial = sphereMaterial;

            // Sonsuz döngüler: SetLink olmasa Destroy'dan sonra tween hedefsiz kalırdı.
            sphere.transform.DOLocalMoveY(1.6f, 0.4f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(sphere);
            sphere.transform.DOLocalRotate(new Vector3(0f, 360f, 0f), 1f, RotateMode.FastBeyond360)
                .SetLoops(-1, LoopType.Restart).SetEase(Ease.Linear).SetLink(sphere);

            Destroy(sphere, lifetime);
        }
    }
}
