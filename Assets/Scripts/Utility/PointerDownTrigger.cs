using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace UndergroundCatEmpire
{
    public class PointerDownTrigger : MonoBehaviour, IPointerDownHandler
    {
        public UnityEvent onPointerDown = new UnityEvent();

        public void OnPointerDown(PointerEventData eventData)
        {
            onPointerDown.Invoke();
        }
    }
}
