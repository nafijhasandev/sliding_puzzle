using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Tile1 : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    public Image image;
    private GameManagerThree managers;
    private Vector2 startPos;
   

    
    public void Init(GameManagerThree pManager) => managers = pManager;

    public void OnPointerClick(PointerEventData eventData) {
        if (managers!= null) managers.HandleMove(this, false);
         if (GameTimer.Instance != null)
        {
            GameTimer.Instance.StartTimer();
        }
    }

    public void OnBeginDrag(PointerEventData eventData) => startPos = eventData.position;
    public void OnDrag(PointerEventData eventData) { } 
    public void OnEndDrag(PointerEventData eventData) {
        if (managers!= null) managers.HandleMove(this, true, startPos, eventData.position);
    }
}