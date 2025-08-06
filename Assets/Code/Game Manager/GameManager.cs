using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager gameInstance;
    [Header("Lists")]
    public List<PlayerController> players;
    public List<TankPawn> pawns;
    public List<AIController> AI;

    [Header("Prefabs")]
    public GameObject playerPawnPrefab;
    public GameObject playerControllerPrefab;

    [Header("Helper Objects")]
    public LevelGenerator levelGenerator;
    public float spawnX;
    public float spawnZ;
    public float spawnY;
    public Vector3 playerSpawn;
    public GameObject playerPawn;

    private void Awake()
    {
        if (gameInstance == null)
        {
            // Set instance of GM to our static variable
            gameInstance = this;

            // Prevent object destruction on scene load
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Prevents multiple GMs from existing
            Destroy(gameObject);
        }



    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Level Generation
        levelGenerator.GenerateLevel();
        //Player Spawn
        //playerSpawn = GameObject.Find("PlayerSpawnPoint").GetComponent<Vector3> ();
        spawnZ = levelGenerator.startRow *-50;
        spawnX = levelGenerator.startCol *50;
        spawnY = 0;
        playerSpawn = new (spawnX, spawnY, spawnZ);
        SpawnStart(playerSpawn);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SpawnStart(Vector3 spawnPosition)
    {
        GameObject tempPlayerControllerObject = Instantiate<GameObject>(playerControllerPrefab); //Create player object and copy of controller using prefab
        tempPlayerControllerObject.transform.position = Vector3.zero; //Move to 0,0,0
        PlayerController tempPlayerController = tempPlayerControllerObject.GetComponent<PlayerController>(); //Get component for controller
        //players.Add(tempPlayerController);

        GameObject tempPlayerPawnObject = Instantiate<GameObject>(playerPawnPrefab); //Create Tank Pawn object and copy of Tank using prefab
        TankPawn tempPlayerPawn = tempPlayerPawnObject.GetComponent<TankPawn>(); //Get component for Tank Pawn
        tempPlayerPawnObject.transform.position = spawnPosition; //Creates tank at Spawn Point
        //pawns.Add(tempPlayerPawn);

        tempPlayerController.pawn = tempPlayerPawn; // Connect pawn to controller
    }
}
