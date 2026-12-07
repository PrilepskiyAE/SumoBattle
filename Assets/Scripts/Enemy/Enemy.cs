using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[DisallowMultipleComponent]
public class Enemy : MonoBehaviour
{
    [Header("Behaviour")]
    [SerializeField] private EnemyBehaviour initialBehaviour;

    [Header("Lifetime")]
    [SerializeField] private float destroyBelowY = -10f;

    private Rigidbody enemyRb;
    private EnemyBehaviour currentBehaviour;
    private Transform target;

    private EnemyPool ownerPool;
    private bool isSpawned;
    private bool isInitialized;

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        if (isInitialized)
        {
            return;
        }

        enemyRb = GetComponent<Rigidbody>();

        if (initialBehaviour == null)
        {
            initialBehaviour = GetComponent<EnemyBehaviour>();
        }

        currentBehaviour = initialBehaviour;
        isInitialized = true;
    }

    internal void Spawn(
        EnemyPool pool,
        Vector3 position,
        Quaternion rotation,
        Transform newTarget)
    {
        Initialize();

        ownerPool = pool;
        target = newTarget;
        currentBehaviour = initialBehaviour;

        transform.SetPositionAndRotation(position, rotation);
        enemyRb.position = position;
        enemyRb.rotation = rotation;

        ResetVelocity();

        isSpawned = true;
        gameObject.SetActive(true);

        enemyRb.WakeUp();
    }

    private void FixedUpdate()
    {
        if (!isSpawned || enemyRb.position.y < destroyBelowY)
        {
            return;
        }

        if (currentBehaviour != null)
        {
            currentBehaviour.Execute(enemyRb, target);
        }
    }

    private void Update()
    {
        if (isSpawned && transform.position.y < destroyBelowY)
        {
            Despawn();
        }
    }

    public void Despawn()
    {
        if (!isSpawned)
        {
            return;
        }

        if (ownerPool != null)
        {
            ownerPool.Release(this);
        }
        else
        {
            PrepareForPool();
        }
    }

    internal void PrepareForPool()
    {

        isSpawned = false;
        target = null;

        ResetVelocity();

        gameObject.SetActive(false);
    }

    private void ResetVelocity()
    {
        if (enemyRb == null || enemyRb.isKinematic)
        {
            return;
        }

#if UNITY_6000_0_OR_NEWER
        enemyRb.linearVelocity = Vector3.zero;
#else
        enemyRb.velocity = Vector3.zero;
#endif

        enemyRb.angularVelocity = Vector3.zero;
    }

    private void OnDisable()
    {
        if (isSpawned)
        {
            Despawn();
        }
    }

    private void OnDestroy()
    {
        if (ownerPool != null)
        {
            ownerPool.Forget(this);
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