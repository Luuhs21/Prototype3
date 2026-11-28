using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    //variables
    //calling the prefab at the scene 
    public GameObject obstaclePrefab;
    private Vector3 spawnPos = new Vector3(25, 0, 0);
    //setting a value to the start delay, better than put a fixer number
    private float startDelay = 2;
    //same idea, instead of a fixer number, using a variable to change
    private float repeatRate = 2;
    //reference to the script
    private PlayerController playerControllerScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //calling through the reference the script
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
        //invoking method calls a method, the time will start and the time that will repeat
        InvokeRepeating("SpawnObstacle", startDelay, repeatRate);
    }

    // Update is called once per frame
    void Update()
    {

    }

    //method
    void SpawnObstacle()
    {
        if (playerControllerScript.gameOver == false)
        {
            //method to instantiate the objects on the scene
            Instantiate(obstaclePrefab, spawnPos, obstaclePrefab.transform.rotation);
        }

    }
}
