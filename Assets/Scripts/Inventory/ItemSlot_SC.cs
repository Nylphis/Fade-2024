using UnityEngine;
using UnityEngine.EventSystems;

public class ItemSlot_SC : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            eventData.pointerDrag.GetComponent<RectTransform>().anchoredPosition = GetComponent<RectTransform>().anchoredPosition;
        }
        Debug.Log("OnDrop");
    }
}
