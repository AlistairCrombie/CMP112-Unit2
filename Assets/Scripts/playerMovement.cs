using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class playerMovement : MonoBehaviour
{
    private CapsuleCollider2D capCollider;
    private CircleCollider2D cirCollider;
    private Rigidbody2D rb;
    private bool moveEnabled = true;
    public float jumpHeight;
    public float slideTime;



    //Slide Co-routine
    IEnumerator slide()
    {
        moveEnabled = false;
        capCollider.enabled = false;
        cirCollider.enabled = true;

        yield return new WaitForSeconds(slideTime);

        capCollider.enabled = true;
        cirCollider.enabled = false;
        moveEnabled = true;
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        capCollider = GetComponent<CapsuleCollider2D>();
        cirCollider = GetComponent<CircleCollider2D>();
    }



    // Update is called once per frame
    void FixedUpdate()
    {
        //Jump
        if (Input.GetAxis("Jump") > 0 && transform.position.y < 0.01 && moveEnabled)
        {
            rb.linearVelocityY = 0;
            rb.AddForce(Vector2.up * jumpHeight, ForceMode2D.Impulse);
        }


        //Slide
        if (Input.GetAxis("Slide") > 0 && transform.position.y < 0.01 && moveEnabled)
        {
            StartCoroutine(slide());
        }
    }
}
