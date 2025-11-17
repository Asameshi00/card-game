using UnityEngine;
using UnityEngine.EventSystems;

namespace InGame.Controller
{
    public class DropPlace : MonoBehaviour, IDropHandler
    {
        public void OnDrop(PointerEventData eventData)
        {
            var cardMovement = eventData.pointerDrag.GetComponent<CardMovement>();
            if (cardMovement != null)
            {
                cardMovement.defaultParent = this.transform;
            }
        }
    }
}