using UnityEngine;
using UnityEngine.EventSystems;

public class ActionButton : MonoBehaviour, IPointerDownHandler
{
    public PlayerActionInput actionInput;
    public PlayerAction action;

    public void OnPointerDown(PointerEventData eventData)
    {
        actionInput.DoAction(action);
    }
}
