using UnityEngine;

public class playerCollision : MonoBehaviour
{
    int obstacleCol = 9;

    private void Start()
    {
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == obstacleCol)
        {
            Destroy(gameObject);
        }
    }
}
