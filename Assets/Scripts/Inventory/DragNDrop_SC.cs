using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragNDrop_SC : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    [SerializeField] private Canvas canvas;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Centre l’objet sur le pointeur de la souris au début du drag
        Debug.Log("Press");
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;
        
        RectTransform parentRect = rectTransform.parent as RectTransform;
        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect,eventData.position, canvas.worldCamera, out localPoint)) // canvas.worldCamera n'est nécéssaire qui si le canvas en screen space camera ou en world space
        {
            rectTransform.anchoredPosition = localPoint;
        }
        Debug.Log("BeginDrag");
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor; //ajoute à la position de l'objet la quantité de mouvement qu'a fait la souris depuis sa dernière update, le tout divisé par le facteur de scale du canvas, pour éviter un décalage si scale objet != 1
        Debug.Log("Dragging");
    }


    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        Debug.Log("EndDrag");
    }
}
