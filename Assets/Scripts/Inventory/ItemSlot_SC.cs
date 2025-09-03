using UnityEngine;
using UnityEngine.EventSystems;

public class ItemSlot_SC : MonoBehaviour, IDropHandler
{
    public Item_SC item;
    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            eventData.pointerDrag.GetComponent<RectTransform>().position = GetComponent<RectTransform>().position;
            item = eventData.pointerDrag.GetComponent<Item_SC>();
        }
        Debug.Log("OnDrop");
    }
}
