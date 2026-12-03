using UnityEngine;

public interface IPowerupEffect
{
    void Apply(Rigidbody owner);

    void OnCollision(
        Collision collision,
        Rigidbody owner
    );

    void Expire(Rigidbody owner);
}

public interface IActivatablePowerupEffect : IPowerupEffect
{
    void Activate(Rigidbody owner);
}
