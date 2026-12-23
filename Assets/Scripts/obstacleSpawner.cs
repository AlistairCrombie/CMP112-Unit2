using System;
using System.Collections;
using System.Data.SqlTypes;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;

public class obstacleSpawner : MonoBehaviour
{
    public float spawnDelay;
    public AnimationCurve odds;
    public GameObject[] obstacleList;
    private bool ready = true;

    //Spawning coroutine
    IEnumerator spawn()
    {
        ready = false;

        //Choose a random obstacle from the list, favouring the extreme values
        int chosen = Mathf.RoundToInt(odds.Evaluate(UnityEngine.Random.value));

        //Add chosen obstacle to scene
        GameObject obstacle = Instantiate(obstacleList[chosen]);
        obstacle.transform.position = transform.position;

        //Delay spawning
        yield return new WaitForSeconds(spawnDelay);

        //Re-enable spawning
        ready = true;
    }

    //Called once per frame
    void Update()
    {
        //Spawn next obstacle
        if (ready)
        {
            StartCoroutine(spawn());
        }
    }
}
