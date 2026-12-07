using UnityEngine;

[DisallowMultipleComponent]
public sealed class FleeBehaviour : EnemyBehaviour
{
    [SerializeField, Min(0f)] private float moveForce = 4f;
    [SerializeField, Min(0f)] private float safeDistance = 10f;

    public override void Execute(Rigidbody body, Transform target)
    {
        if (target == null)
        {
            return;
        }

        Vector3 offset = body.position - target.position;

        float safeDistanceSquared = safeDistance * safeDistance;

        if (offset.sqrMagnitude >= safeDistanceSquared)
        {
            return;
        }

        Vector3 direction;

        if (offset.sqrMagnitude > 0.0001f)
        {
            direction = offset.normalized;
        }
        else
        {
           
            direction = body.rotation * Vector3.forward;
        }

        body.AddForce(
            direction * moveForce,
            ForceMode.Force
        );
    }
}