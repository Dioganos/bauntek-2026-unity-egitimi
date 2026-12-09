using UnityEngine;

namespace JamDemo
{
    /// <summary>ClickRaycaster'ın tıklamada çağırdığı arayüz.</summary>
    public interface IClickable
    {
        void OnClicked(RaycastHit hit);
    }
}
