using UnityEngine;

public class obstacleMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed;

    //Called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        //Move to the left at a constant speed
        rb.linearVelocityX = -speed;
    }

    //Called once per frame
    void Update()
    {
        //Delete if out of range
        if (transform.position.x < -10)
        {
            Destroy(gameObject);
        }
    }
}
