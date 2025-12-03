using UnityEngine;
using UnityEngine.EventSystems;

public class Draggable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler {

    [HideInInspector]
    public Transform originalParent;
    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;

    private void Awake() {
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();
    }

    public void OnBeginDrag(PointerEventData eventData) {
        originalParent = transform.parent; //le slot d'origine
        transform.SetParent(transform.root);
        canvasGroup.blocksRaycasts = false; //Fais comme si cet objet n’existait pas pour la souris
    }

    public void OnDrag(PointerEventData eventData) {
        rectTransform.anchoredPosition += eventData.delta / transform.root.GetComponent<Canvas>().scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData) {
        transform.SetParent(originalParent);
        canvasGroup.blocksRaycasts = true;
        rectTransform.anchoredPosition = Vector2.zero;
    }   
}