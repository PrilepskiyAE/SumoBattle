using System;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class PlayerInputReader : MonoBehaviour
{
    private InputSystem_Actions controls;

    public Vector2 Movement { get; private set; }

    public event Action AbilityRequested;

    private void Awake()
    {
        controls = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        controls.Player.Enable();
        controls.Player.Attack.performed += OnAbilityPerformed;
    }

    private void OnDisable()
    {
        if (controls == null)
            return;

        controls.Player.Attack.performed -= OnAbilityPerformed;
        controls.Player.Disable();

        Movement = Vector2.zero;
    }

    private void Update()
    {
        Movement = controls.Player.Move.ReadValue<Vector2>();
        Movement = Vector2.ClampMagnitude(Movement, 1f);
    }

    private void OnAbilityPerformed(
        InputAction.CallbackContext context)
    {
        AbilityRequested?.Invoke();
    }

    private void OnDestroy()
    {
        controls?.Dispose();
    }
}