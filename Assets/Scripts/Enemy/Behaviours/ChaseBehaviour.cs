using UnityEngine;

[DisallowMultipleComponent]
public sealed class ChaseBehaviour : EnemyBehaviour
{

    [SerializeField, Min(0f)] private float moveForce = 3f;
    [SerializeField, Min(0f)] private float stopDistance = 0.5f;
    public override void Execute(Rigidbody body, Transform target)
    {
        if (target == null)
        {
            return;
        }

        Vector3 offset = target.position - body.position;

        float stopDistanceSquared = stopDistance * stopDistance;

        if (offset.sqrMagnitude <= stopDistanceSquared)
        {
            return;
        }

        Vector3 direction = offset.normalized;

        body.AddForce(
            direction * moveForce,
            ForceMode.Force
        );
    }
}

