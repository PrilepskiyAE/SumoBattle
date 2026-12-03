using UnityEngine;
using System;


[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Dependencies")]

    [SerializeField]
    private PlayerInputReader _input;

    [SerializeField]
    private Transform _movementCamera;

    [Header("Movement")]

    [SerializeField, Min(0f)]
    private float _acceleration = 15f;

    [Header("Death")]

    [SerializeField]
    private float _deathHeight = -10f;

    private Rigidbody _body;
    private bool _movementBlocked;

    public bool IsAlive { get; private set; } = true;

    public bool CanMove =>
        IsAlive && !_movementBlocked;

    public event Action Died;

    private void Awake()
    {
        _body = GetComponent<Rigidbody>();

        if (_input == null || _movementCamera == null)
        {
            Debug.LogError(
                $"{nameof(PlayerMovement)}: назначь " +
                "Input и Movement Camera в Inspector.",
                this
            );

            enabled = false;
        }
    }

    private void Update()
    {
        if (IsAlive && transform.position.y < _deathHeight)
        {
            Kill();
        }
    }

    private void FixedUpdate()
    {
        if (!CanMove ||
            _input == null ||
            _movementCamera == null)
        {
            return;
        }

      
        Vector3 forward = Vector3.ProjectOnPlane(
            _movementCamera.forward,
            Vector3.up
        );

       
        if (forward.sqrMagnitude < 0.0001f)
        {
            forward = Vector3.Cross(
                _movementCamera.right,
                Vector3.up
            );
        }

        forward.Normalize();

        Vector3 right = Vector3.Cross(
            Vector3.up,
            forward
        ).normalized;

        Vector2 input = _input.Movement;

        Vector3 direction =
            right * input.x +
            forward * input.y;

        _body.AddForce(
            direction * _acceleration,
            ForceMode.Acceleration
        );
    }

    public void SetMovementBlocked(bool blocked)
    {
        _movementBlocked = blocked;
    }

    public void Kill()
    {
        if (!IsAlive)
            return;

        IsAlive = false;

       // _input.DisableInput();

        Died?.Invoke();
    }
}