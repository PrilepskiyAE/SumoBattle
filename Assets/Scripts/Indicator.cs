using UnityEngine;

public class Indicator : MonoBehaviour
{
    [SerializeField] private Transform player;
    [Header("Положение над полем")]
    [SerializeField] private float groundY = 0f;
    [SerializeField, Min(0f)] private float surfaceOffset = 0.02f;



    private void LateUpdate()
    {
        if (player == null)
        {
            return;
        }

        Vector3 playerPosition = player.position;

        transform.position = new Vector3(
            playerPosition.x,
            groundY + surfaceOffset,
            playerPosition.z
        );
    }
}

