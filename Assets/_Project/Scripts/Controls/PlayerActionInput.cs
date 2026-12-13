using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerActionInput : MonoBehaviour
{
    public PlayerController player;
    public PlayerPowers powers;

    [HideInInspector] public bool inputEnabled = true;

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.spaceKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame)
            DoAction(PlayerAction.Jump);

        if (keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame)
            DoAction(PlayerAction.Slide);

        if (keyboard.eKey.wasPressedThisFrame)
            DoAction(PlayerAction.Power);
    }

    public void DoAction(PlayerAction action)
    {
        if (!inputEnabled)
            return;

        if (action == PlayerAction.Jump)
            player.PressJump();
        else if (action == PlayerAction.Slide)
            player.PressSlide();
        else if (action == PlayerAction.Power)
            powers.UseShield();
    }
}
