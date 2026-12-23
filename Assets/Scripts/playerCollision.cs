using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class playerCollision : MonoBehaviour
{
    private int score = 0;
    public TMP_Text scoreText;
    private int obstacleCol = 9;

    //Called 60 times per second
    private void FixedUpdate()
    {
        //Get details on object directly behind player
        RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x - 1, transform.position.y), Vector2.left);

        //Check if object is present
        if (hit)
        {
            //Check if object isn't a trigger
            if (hit.collider.isTrigger == false)
            {
                //Update score
                score += 1;
                scoreText.text = score.ToString();

                //Change object to a trigger
                hit.collider.isTrigger = true;
            }
        }
    }

    //Called when colliding with another object
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Check if other object is an obstacle
        if (collision.gameObject.layer == obstacleCol)
        {
            //Destroy player
            Destroy(gameObject);

            //Reset scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
