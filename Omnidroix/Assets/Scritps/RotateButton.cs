using UnityEngine;
using UnityEngine.EventSystems;

public class RotateButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public CircleSelector selector;
    public bool isRight;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (isRight)
            selector.HoldRight(true);
        else
            selector.HoldLeft(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (isRight)
            selector.HoldRight(false);
        else
            selector.HoldLeft(false);
    }
}
