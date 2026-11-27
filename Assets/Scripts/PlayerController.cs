using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    public InputAction jumpAction;
    public float jumpForce = 10;
    public float playerGravity;
    public bool isOnTheGround = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();        
        jumpAction.Enable();
        Physics.gravity *= playerGravity;
    }

    // Update is called once per frame
    void Update()
    {
        playerJump();

    }

    void playerJump()
    {
        if (jumpAction.triggered && isOnTheGround)
        {
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isOnTheGround = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        isOnTheGround = true;
    }
}
