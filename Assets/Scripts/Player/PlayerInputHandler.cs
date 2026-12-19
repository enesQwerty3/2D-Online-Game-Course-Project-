using Unity.Services.Lobbies.Models;
using Unity.VisualScripting;
using UnityEngine.InputSystem;
using static Controls;
using UnityEngine;

public class PlayerInputHandler : MonoBehaviour, IPlayerActions
{
    private Controls controls;
    PlayerMovement playerMovement;

    private void OnEnable()
    {
        if (controls == null)
        {
            controls = new Controls();
            controls.Player.SetCallbacks(this);
        }

        controls.Player.Enable();
    }
    
    void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
    
    }

    void IPlayerActions.OnMove(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Vector2 movement = context.ReadValue<Vector2>();
            playerMovement?.Move(movement.y);    
            playerMovement?.Rotate(movement.x * -1);
        }

        else if(context.canceled)
        {
            playerMovement?.StopMove();
            playerMovement?.StopRotate();
        }
        
    }

    void IPlayerActions.OnLook(InputAction.CallbackContext context)
    {

    }

    void IPlayerActions.OnSprint(InputAction.CallbackContext context)
    {

    }

    void IPlayerActions.OnPrimaryFire(InputAction.CallbackContext context)
    {

    }

    void IPlayerActions.OnSecondaryFire(InputAction.CallbackContext context)
    {

    }
}
