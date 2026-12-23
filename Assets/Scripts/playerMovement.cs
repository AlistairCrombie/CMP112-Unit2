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
        //Prevent jumping mid-slide
        moveEnabled = false;

        //Change collider
        capCollider.enabled = false;
        cirCollider.enabled = true;

        //Play sliding animation
        animator.SetTrigger("sliding");

        //Wait until slide is over
        yield return new WaitForSeconds(slideTime);

        //Play recovery animation
        animator.SetTrigger("slideEnd");

        //Switch collider
        capCollider.enabled = true;
        cirCollider.enabled = false;

        //Allow jumping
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



    //Called once per frame
    void FixedUpdate()
    {
        //Check if player is touching the ground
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
            
            //Play jumping animation
            animator.SetTrigger("jumping");
            
            //Launch player into the air
            rb.AddForce(Vector2.up * jumpHeight, ForceMode2D.Impulse);
        }

        //Check if falling
        if (rb.linearVelocityY < 0)
        {
            //Play falling animation
            animator.ResetTrigger("landing");
            animator.SetTrigger("falling");
        }
        //Check if player has landed after jumping
        else if (grounded)
        {
            //Play landing animation
            animator.ResetTrigger("falling");
            animator.SetTrigger("landing");
        }

        //Slide
        if (Input.GetAxis("Slide") > 0 && grounded && moveEnabled)
        {
            //Play wind-up animation
            animator.SetTrigger("slideBegin");

            //Begin sliding
            StartCoroutine(slide());
        }
    }
}
