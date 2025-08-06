using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class LevelGenerator : MonoBehaviour
{
    private Room[,] grid; //List of all rooms in level
    public List<Room> roomPrefabs;
    public int numRows;
    public int numCols;
    public int tileWidth;
    public int tileHeight;
    public int startRow;
    public int startCol;

    public enum levelRandomType { Random, Seeded, MapOfDay}
    public int levelSeed;
    public levelRandomType randomType;

    public void SeedRandomizer()
    {
        //Switch RNG type
        switch (randomType)
        {
            case levelRandomType.Random:
                Random.InitState((int)System.DateTime.Now.Ticks);
                break;
            case levelRandomType.Seeded:
                Random.InitState(levelSeed);
                break;
            case levelRandomType.MapOfDay:
                Random.InitState((int)System.DateTime.Today.Ticks);
                break;
        }
    }

    public void GenerateLevel()
    {
        //Create our level
        //Seed the generator
        SeedRandomizer();

        //Make array of rooms correct size based on number of rows/cols
        grid = new Room[numCols, numRows];
        startRow = Random.Range(0, numRows);
        startCol = Random.Range(0, numCols);

        //For every row
        for (int currentRow = 0; currentRow < numRows; currentRow += 1)
        {
            //Look at every col in row
            for (int currentCol = 0; currentCol < numCols; currentCol += 1)
            {
                //Instantiate a room
                if (currentRow == startRow && currentCol == startCol)
                {
                    GameObject startRoom = Instantiate(GetStartRoomPrefab().gameObject, Vector3.zero, Quaternion.identity) as GameObject;

                    //Move into position
                    float xPosition = currentCol * tileWidth;
                    float zPosition = currentRow * tileHeight;
                    startRoom.transform.position = new Vector3(xPosition, -1, -zPosition);
                    grid[currentCol, currentRow] = startRoom.GetComponent<Room>();
                    Generate(startRoom, currentRow, currentCol);
                    //roomPrefabs.RemoveAt(1);

                }

                else
                {
                    GameObject tempRoom = Instantiate(GetRandomRoomPrefab().gameObject, Vector3.zero, Quaternion.identity) as GameObject;

                    //Move into position
                    float xPosition = currentCol * tileWidth;
                    float zPosition = currentRow * tileHeight;
                    tempRoom.transform.position = new Vector3(xPosition, -1, -zPosition);
                    Generate(tempRoom, currentRow, currentCol);
                }
            }
        }
    }

    public GameObject GetRandomRoomPrefab()
    {
        //return a random room from the list
        Room randomRoom = roomPrefabs[Random.Range(1, roomPrefabs.Count)];
        return randomRoom.gameObject;
    }
    public GameObject GetStartRoomPrefab()
    {
        //return a random room from the list
        Room randomRoom = roomPrefabs[0];
        return randomRoom.gameObject;
    }

    public virtual void Generate(GameObject LevelPiece, int currentRow, int currentCol)
    {
        //Save to the grid
        grid[currentCol, currentRow] = LevelPiece.GetComponent<Room>();

         //If bottom row, open North
        if (currentRow == 0)
        {
        grid[currentCol, currentRow].doorSouth.SetActive(false);
        }
        //If top, open South
        else if (currentRow == numRows - 1)
        {
            grid[currentCol, currentRow].doorNorth.SetActive(false);
        }
        //Otherwise open both
        else
        {
            grid[currentCol, currentRow].doorNorth.SetActive(false);
            grid[currentCol, currentRow].doorSouth.SetActive(false);
        }

        //If bottom row, open East
        if (currentCol == 0)
        {
            grid[currentCol, currentRow].doorEast.SetActive(false);
        }
        //If top, open West
        else if (currentCol == numCols - 1)
        {
            grid[currentCol, currentRow].doorWest.SetActive(false);
        }
        //Otherwise open both
        else
        {
            grid[currentCol, currentRow].doorEast.SetActive(false);
            grid[currentCol, currentRow].doorWest.SetActive(false);
        }
    }

}
