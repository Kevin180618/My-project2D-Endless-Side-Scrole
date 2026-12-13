using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class SwipeDetector : MonoBehaviour
{
    public PlayerActionInput actionInput;
    public float minSwipeDistance = 0.06f;

    private ButtonControl press;
    private Vector2Control position;
    private Vector2 startPosition;
    private List<RaycastResult> uiHits = new List<RaycastResult>();

    void Update()
    {
        if (Touchscreen.current != null)
        {
            foreach (TouchControl touch in Touchscreen.current.touches)
            {
                if (touch.press.wasPressedThisFrame)
                    StartSwipe(touch.press, touch.position, touch.startPosition.ReadValue());
            }
        }

        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            StartSwipe(mouse.leftButton, mouse.position, mouse.position.ReadValue());

        if (press != null)
            CheckSwipe();
    }

    void StartSwipe(ButtonControl newPress, Vector2Control newPosition, Vector2 newStart)
    {
        if (IsOverUI(newStart))
            return;

        press = newPress;
        position = newPosition;
        startPosition = newStart;
    }

    void CheckSwipe()
    {
        Vector2 swipe = position.ReadValue() - startPosition;
        float swipeY = Mathf.Abs(swipe.y);
        bool isSwipe = swipeY >= minSwipeDistance * Screen.height && swipeY >= Mathf.Abs(swipe.x);

        if (isSwipe)
            actionInput.DoAction(swipe.y > 0f ? PlayerAction.Jump : PlayerAction.Slide);

        if (isSwipe || !press.isPressed)
            press = null;
    }

    bool IsOverUI(Vector2 screenPosition)
    {
        PointerEventData pointer = new PointerEventData(EventSystem.current);
        pointer.position = screenPosition;
        EventSystem.current.RaycastAll(pointer, uiHits);
        return uiHits.Count > 0;
    }
}
