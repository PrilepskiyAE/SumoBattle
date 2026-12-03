using UnityEngine;
using System;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody))]
public class PlayerPowerupController : MonoBehaviour
{
    [Header("Dependencies")]

    [SerializeField]
    private PlayerInputReader _input;

    [SerializeField]
    private PlayerMovement _movement;

    private Rigidbody _body;
    private IPowerupEffect _activeEffect;

    public bool HasPowerup => _activeEffect != null;

    public float RemainingTime { get; private set; }

    public event Action<bool> PowerupChanged;

    private void Awake()
    {
        _body = GetComponent<Rigidbody>();

        if (_input == null || _movement == null)
        {
            Debug.LogError(
                $"{nameof(PlayerPowerupController)}: " +
                "назначь Input и Movement в Inspector.",
                this
            );

            enabled = false;
        }
    }

    private void OnEnable()
    {
        _input.AbilityRequested += HandleAbilityRequested;
        _movement.Died += HandlePlayerDied;

        
        if (!_movement.IsAlive)
        {
            Clear();
        }
    }

    private void OnDisable()
    {
        if (_input != null)
        {
            _input.AbilityRequested -= HandleAbilityRequested;
        }

        if (_movement != null)
        {
            _movement.Died -= HandlePlayerDied;
        }

        Clear();
    }

    private void Update()
    {
        if (!HasPowerup)
            return;

        RemainingTime = Mathf.Max(
            0f,
            RemainingTime - Time.deltaTime
        );

        if (RemainingTime <= 0f)
        {
            Clear();
        }
    }

    public void SetEffect(
        IPowerupEffect effect,
        float duration)
    {
        if (effect == null)
        {
            throw new ArgumentNullException(nameof(effect));
        }

        if (duration <= 0f ||
            float.IsNaN(duration) ||
            float.IsInfinity(duration))
        {
            throw new ArgumentOutOfRangeException(
                nameof(duration)
            );
        }

        if (!isActiveAndEnabled || !_movement.IsAlive)
            return;

        Clear();

        _activeEffect = effect;
        RemainingTime = duration;

        _activeEffect.Apply(_body);

        PowerupChanged?.Invoke(true);
    }

    public void Clear()
    {
        if (!HasPowerup)
            return;

        IPowerupEffect previousEffect = _activeEffect;

        _activeEffect = null;
        RemainingTime = 0f;

        previousEffect.Expire(_body);

        PowerupChanged?.Invoke(false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!_movement.IsAlive)
            return;

        _activeEffect?.OnCollision(collision, _body);
    }

    private void HandleAbilityRequested()
    {
        if (!_movement.IsAlive || !HasPowerup)
            return;

        if (_activeEffect is IActivatablePowerupEffect ability)
        {
            ability.Activate(_body);
        }
    }

    private void HandlePlayerDied()
    {
        Clear();
    }
}
