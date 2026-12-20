using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class playerMovement : MonoBehaviour
{
    private CapsuleCollider2D capCollider;
    private CircleCollider2D cirCollider;
    private Rigidbody2D rb;
    private Animator animator;
    private bool moveEnabled = true;
    private bool grounded = true;

    public float jumpHeight;
    public float slideTime;



    //Slide Co-routine
    IEnumerator slide()
    {
        moveEnabled = false;
        capCollider.enabled = false;
        cirCollider.enabled = true;

        animator.SetTrigger("sliding");

        yield return new WaitForSeconds(slideTime);

        animator.SetTrigger("slideEnd");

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
        animator = GetComponent<Animator>();
    }



    // Update is called once per frame
    void FixedUpdate()
    {
        if (transform.position.y <= 1)
        {
            grounded = true;
        }
        else
        {
            grounded = false;
        }

        //Jump
        if (Input.GetAxis("Jump") > 0 && grounded && moveEnabled)
        {
            rb.linearVelocityY = 0;
            animator.SetTrigger("jumping");
            rb.AddForce(Vector2.up * jumpHeight, ForceMode2D.Impulse);
        }

        if (rb.linearVelocityY < 0)
        {
            animator.ResetTrigger("landing");
            animator.SetTrigger("falling");
        }
        else if (grounded)
        {
            animator.ResetTrigger("falling");
            animator.SetTrigger("landing");
        }

        //Slide
        if (Input.GetAxis("Slide") > 0 && grounded && moveEnabled)
        {
            animator.SetTrigger("slideBegin");
            StartCoroutine(slide());
        }
    }
}
