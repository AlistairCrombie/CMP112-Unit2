using UnityEngine;

public class cameraFollow : MonoBehaviour
{
    public GameObject player;
    private Vector3 playerPos;



    // Update is called once per frame
    void LateUpdate()
    {
        playerPos = player.transform.position;
        if (playerPos.y <= 1)
        {
            playerPos.y = 1;
        }

        transform.position = new Vector3(playerPos.x, playerPos.y, -10);
    }
}
