using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class PlayerInputsManager : MonoBehaviour
{
    private PlayerInputs _inputs = null;
    private PlayerCharacter _character = null;

    private void Awake()
    {
        _character = GetComponent<PlayerCharacter>();

        _inputs = new PlayerInputs();
        _inputs.Player.Jump.started += _ => _character.StartJump();
        _inputs.Player.Dash.started += _ => _character.Dash();
        _inputs.Player.Attack_Heavy.started += _ => _character.Attack_Heavy();
        _inputs.Player.Attack_Light.started += _ => _character.Attack_Light();
        _inputs.Player.Interact.started += _ => _character.Interact();
        _inputs.Player.Pause.started += _ => _character.Pause();
        _inputs.Player.Jump.canceled += _ => _character.CancelJumpenum();
        _inputs.Enable();
    }

    private void FixedUpdate()
    {
        _character.GetMovementInput(_inputs.Player.Move.ReadValue<Vector2>());
        

    }
}
