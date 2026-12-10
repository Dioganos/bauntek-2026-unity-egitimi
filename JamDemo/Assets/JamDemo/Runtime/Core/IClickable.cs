using UnityEngine;

namespace JamDemo
{
    /// <summary>
    /// ClickRaycaster'ın tıklamada çağırdığı arayüz. Alternatif yol; sahnelerdeki bileşenler
    /// bunun yerine EventSystem'in IPointerClickHandler arayüzünü uygular.
    /// </summary>
    public interface IClickable
    {
        void OnClicked(RaycastHit hit);
    }
}
