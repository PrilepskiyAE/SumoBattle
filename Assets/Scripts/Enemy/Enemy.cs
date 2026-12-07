using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(EnemyBehaviour))]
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


    private void Awake()
    {
        enemyRb = GetComponent<Rigidbody>();

        
        if (currentBehaviour == null)
        {
            currentBehaviour = initialBehaviour;
        }

  
         GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                target = playerObject.transform;
            }
            else
            {
                Debug.LogWarning(
                    $"[{nameof(Enemy)}] Активный игрок с тегом Player не найден.",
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
