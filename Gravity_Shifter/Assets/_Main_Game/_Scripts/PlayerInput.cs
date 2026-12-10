using System;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public event EventHandler onJump;
    public event EventHandler onDash;
    public event EventHandler onChangeGravity;

    private PlayerInputActions playerInputActions;


    private void Start()
    {
        playerInputActions = new PlayerInputActions();
        playerInputActions.Enable();
        playerInputActions.Player.Jump.started += Jump_performed;
        playerInputActions.Player.Dash.started += Dash_performed;
        playerInputActions.Player.ShiftGravity.started += ShiftGravity_started;
    }

    private void OnDisable()
    {
        playerInputActions.Player.Jump.started -= Jump_performed;
        playerInputActions.Player.Dash.started -= Dash_performed;
        playerInputActions.Player.ShiftGravity.started -= ShiftGravity_started;
    }
    private void ShiftGravity_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        onChangeGravity?.Invoke(this, EventArgs.Empty);
    }

    private void Dash_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        onDash?.Invoke(this,EventArgs.Empty);
    }

    private void Jump_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        onJump?.Invoke(this, EventArgs.Empty);
    }

}
