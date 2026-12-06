using UnityEngine;

[DisallowMultipleComponent]
public sealed class PatrolBehaviour : EnemyBehaviour
{
    [SerializeField] private Transform[] patrolPoints;

    [SerializeField, Min(0f)] private float moveForce = 3f;
    [SerializeField, Min(0.01f)] private float arrivalDistance = 1f;

    private int currentPointIndex;

    public override void Execute(Rigidbody body, Transform target)
    {
        if (!TryGetCurrentPoint(out Transform point))
        {
            return;
        }

        Vector3 offset = point.position - body.position;

        float arrivalDistanceSquared =
            arrivalDistance * arrivalDistance;

        if (offset.sqrMagnitude <= arrivalDistanceSquared)
        {
            MoveToNextPoint();
            return;
        }

        body.AddForce(
            offset.normalized * moveForce,
            ForceMode.Force
        );
    }

    private bool TryGetCurrentPoint(out Transform point)
    {
        point = null;

        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            return false;
        }

        // Индекс мог стать недействительным после изменения массива.
        currentPointIndex %= patrolPoints.Length;

        // Пропускаем пустые или уничтоженные точки.
        for (int i = 0; i < patrolPoints.Length; i++)
        {
            Transform candidate = patrolPoints[currentPointIndex];

            if (candidate != null)
            {
                point = candidate;
                return true;
            }

            MoveToNextPoint();
        }

        return false;
    }

    private void MoveToNextPoint()
    {
        currentPointIndex =
            (currentPointIndex + 1) % patrolPoints.Length;
    }
}