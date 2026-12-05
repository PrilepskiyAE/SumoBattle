using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[DisallowMultipleComponent]
public class Enemy : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Behaviour")]
    [SerializeField] private EnemyBehaviour initialBehaviour;

    [Header("Lifetime")]
    [SerializeField] private float destroyBelowY = -10f;

    private Rigidbody enemyRb;
    private EnemyBehaviour currentBehaviour;

    public Transform Target => target;
    public EnemyBehaviour CurrentBehaviour => currentBehaviour;

    private void Awake()
    {
        enemyRb = GetComponent<Rigidbody>();

        if (currentBehaviour == null)
        {
            currentBehaviour = initialBehaviour;
        }

        if (currentBehaviour == null)
        {
            Debug.LogWarning(
                $"[{nameof(Enemy)}] Начальная стратегия не назначена.",
                this
            );
        }
    }

    private void FixedUpdate()
    {
        if (enemyRb.position.y < destroyBelowY)
        {
            return;
        }

        if (currentBehaviour == null)
        {
            return;
        }

        currentBehaviour.Execute(enemyRb, target);
    }

    private void Update()
    {
        if (transform.position.y < destroyBelowY)
        {
            Destroy(gameObject);
        }
    }

    public void SetBehaviour(EnemyBehaviour behaviour)
    {
        currentBehaviour = behaviour;
    }
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
