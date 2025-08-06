using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public GameObject objectToSpawn;
    public float firstSpawnDelay;
    public float respawnTime;
    private float nextSpawnTime;
    private GameObject spawnedObject;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nextSpawnTime = Time.time + firstSpawnDelay;
    }

    // Update is called once per frame
    void Update()
    {
        //Check for spawn
        CheckForSpawn();
    }

    public void CheckForSpawn()
    {

        if (spawnedObject == null)
        //Spawn object
        {
            if (Time.time >= nextSpawnTime)
            {
                spawnedObject = Instantiate(objectToSpawn, transform.position, Quaternion.identity) as GameObject;
                nextSpawnTime = Time.time + respawnTime;
            }

        }
        else
        {
            //If spawned object exists, extend respawn time
            nextSpawnTime = Time.time + respawnTime;
        }
    }
}  
