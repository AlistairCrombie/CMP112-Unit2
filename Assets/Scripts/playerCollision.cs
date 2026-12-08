using UnityEngine;

public class playerCollision : MonoBehaviour
{
    LayerMask obstacleCol;

    private void Start()
    {
        obstacleCol = LayerMask.GetMask("Obstacle");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.forceSendLayers.value == obstacleCol)
        {
            Destroy(gameObject);
        }
    }
}
