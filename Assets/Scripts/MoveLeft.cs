using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    //speed that the scenery move
    public float speed = 30;
    private PlayerController playerControllerScript;
    private float leftBound = -15;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //call the playercontroller script
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        moveScene();
        destroyObjectsFromTheScene();

    }

    //methods
    void moveScene()
    {
        if (playerControllerScript.gameOver == false)
        {
            //move the scene to the left instead of the player
            transform.Translate(Vector3.left * Time.deltaTime * speed);
        }
    }

    void destroyObjectsFromTheScene()
    {
        if (transform.position.x < leftBound && gameObject.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }
}
