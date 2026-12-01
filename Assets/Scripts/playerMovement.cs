using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class playerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private CapsuleCollider2D capCollider;
    private CircleCollider2D cirCollider;
    private Vector2 playerPos;
    private bool grounded;
    private bool slideEnabled = true;
    public float speed;
    public float drag;
    public float jumpHeight;
    public float slideThresh;
    LayerMask levelCol;



    //Slide Co-routine
    IEnumerator slide(Vector2 direction)
    {
        slideEnabled = false;
        capCollider.enabled = false;
        cirCollider.enabled = true;
        rb.linearVelocityX = 0;


        rb.AddForce(direction * 2 * speed, ForceMode2D.Impulse);
        
        yield return new WaitUntil(() => (rb.linearVelocityX <= slideThresh && rb.linearVelocityX >= -slideThresh));

        capCollider.enabled = true;
        cirCollider.enabled = false;
        slideEnabled = true;
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        capCollider = GetComponent<CapsuleCollider2D>();
        cirCollider = GetComponent<CircleCollider2D>();
        levelCol = LayerMask.GetMask("Level");
    }



    // Update is called once per frame
    void FixedUpdate()
    {
        print(rb.linearVelocityX);

        //Convert player's position to Vector2
        playerPos = new Vector2 (transform.position.x, transform.position.y);

        //Determine whether player is in contact with the ground
        if ((Physics2D.Raycast(new Vector2(playerPos.x - 0.5f, playerPos.y), Vector2.down, 0.1f, levelCol) || Physics2D.Raycast(new Vector2(playerPos.x + 0.5f, playerPos.y), Vector2.down, 0.1f, levelCol)))
        {
            grounded = true;
        }
        else
        {
            grounded = false;
        }


        //Horizontal Movement
        Vector2 movement = new Vector2(Input.GetAxis("Horizontal"), 0) * speed;

        if (movement.x != 0 && grounded && slideEnabled)
        {
            rb.AddForce(movement);
        }
        else if (slideEnabled)
        {
            rb.AddForce(movement * drag);
        }


        //Jump
        if (Input.GetAxis("Jump") > 0 && grounded && slideEnabled)
        {
            rb.linearVelocityY = 0;
            rb.AddForce(Vector2.up * jumpHeight, ForceMode2D.Impulse);
        }


        //Slide
        if (Input.GetAxis("Slide") > 0 && grounded && slideEnabled)
        {
            StartCoroutine(slide(movement.normalized));
        }
    }
}
