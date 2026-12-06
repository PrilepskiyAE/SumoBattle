using UnityEngine;

public abstract class EnemyBehaviour : MonoBehaviour
{
    public abstract void Execute(Rigidbody body, Transform target);
}
