using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class playerCollision : MonoBehaviour
{
    private int score = 0;
    public TMP_Text scoreText;
    private int obstacleCol = 9;


    private void FixedUpdate()
    {
        if (Physics2D.Raycast(new Vector2(transform.position.x - 1, transform.position.y), Vector2.left).collider.isTrigger == false)
        {
            score += 1;
            scoreText.text = score.ToString();
            Physics2D.Raycast(new Vector2(transform.position.x - 1, transform.position.y), Vector2.left).collider.isTrigger = true;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == obstacleCol)
        {
            Destroy(gameObject);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
