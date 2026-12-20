using Unity.Services.Lobbies.Models;
using Unity.VisualScripting;
using UnityEngine.InputSystem;
using static Controls;
using UnityEngine;

public class PlayerInputHandler : MonoBehaviour, IPlayerActions
{
    private Controls controls;
    PlayerMovement playerMovement;
    FireProjectile playerFireProjectie;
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
        playerFireProjectie = GetComponent<FireProjectile>();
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

    void IPlayerActions.OnAim(InputAction.CallbackContext context)
    {
        playerMovement.Aim(context.ReadValue<Vector2>());
    }

    void IPlayerActions.OnSprint(InputAction.CallbackContext context)
    {

    }

    void IPlayerActions.OnPrimaryFire(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            playerFireProjectie.PrimaryFire();
        }
    }

    void IPlayerActions.OnSecondaryFire(InputAction.CallbackContext context)
    {

    }
}
