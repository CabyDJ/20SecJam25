using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoodCloudsController : MonoBehaviour
{
    [SerializeField]
    private Vector2[] spawns;
    [SerializeField]
    private GameObject[] clouds;
    [SerializeField]
    private float finishLine = -19f;

    private List<GoodCloudController> waitingClouds = new List<GoodCloudController>();
    private List<GoodCloudController> movingClouds = new List<GoodCloudController>();

    int maxClouds = 3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        waitingClouds.Add(clouds[0].GetComponent<GoodCloudController>());
        waitingClouds.Add(clouds[1].GetComponent<GoodCloudController>());
        waitingClouds.Add(clouds[2].GetComponent<GoodCloudController>());
        waitingClouds.Add(clouds[3].GetComponent<GoodCloudController>());

        InitialSpawn();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public Vector2 GetSpawn()
    {
        int rand = Random.Range(0, 4);

        return spawns[rand];
    }

    private void InitialSpawn()
    {
        SpawRandomCloud();

        StartCoroutine(SpawnCount());
    }

    private IEnumerator SpawnCount()
    {
        yield return new WaitForSeconds(Random.Range(10f, 20f));
        SpawRandomCloud();

        if(movingClouds.Count < maxClouds)
            StartCoroutine(SpawnCount());
    }

    private void SpawRandomCloud()
    {
        int random = Random.Range(0, waitingClouds.Count);
        waitingClouds[random].SpawnCloud(GetSpawn());

        movingClouds.Add(waitingClouds[random]);

        waitingClouds.RemoveAt(random);
        //movingClouds++;
    }

    public void StopMoving(GoodCloudController gc)
    {
        SpawnNext();
        //SpawRandomCloud();
        //movingClouds--;
        movingClouds.Remove(gc);

        waitingClouds.Add(gc);

    }

    private void SpawnNext()
    {
        waitingClouds[0].SpawnCloud(GetSpawn());
        movingClouds.Add(waitingClouds[0]);

        waitingClouds.RemoveAt(0);
    }
}
