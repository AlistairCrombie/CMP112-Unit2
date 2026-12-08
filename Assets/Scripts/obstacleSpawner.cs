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

    IEnumerator spawn()
    {
        ready = false;

        int chosen = Mathf.RoundToInt(odds.Evaluate(UnityEngine.Random.Range(0, obstacleList.Length)));

        GameObject obstacle = Instantiate(obstacleList[chosen]);
        obstacle.transform.position = transform.position;

        yield return new WaitForSeconds(spawnDelay);

        ready = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (ready)
        {
            StartCoroutine(spawn());
        }
    }
}
