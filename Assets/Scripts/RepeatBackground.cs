using UnityEngine;

public class RepeatBackground : MonoBehaviour
{
    private Vector3 startPos;
    private float repeatWidth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //get the background start position as reference
        startPos = transform.position;
        //with the boxcollider we can know the exactly size of the background an pass as reference
        repeatWidth = GetComponent<BoxCollider>().size.x / 2;
    }

    // Update is called once per frame
    void Update()
    {
        repeatBackgroundScene();
    }

    void repeatBackgroundScene()
    {
        //see if the background on the position is less than the start position minus the width and restart the scene 
        //position
        if (transform.position.x < startPos.x - repeatWidth)
        {
            transform.position = startPos;
        }
    }
}
