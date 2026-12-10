using UnityEngine;
using DG.Tweening;

public class DOTween : MonoBehaviour
{
    public void Hit()
    {
        transform.DOKill(true);
        transform.DOPunchScale(Vector3.one * .2f, .15f, 8, .5f);

        var cam = Camera.main.transform;
        cam.DOKill(true);
        cam.DOShakePosition(.15f, .3f, 10);
    }
}
