using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    //variables
    private Rigidbody playerRb;
    public InputAction jumpAction;
    private Animator playerAnimation;
    private AudioSource playerAudio;
    public ParticleSystem playerExplosion;
    public ParticleSystem dirtParticle;
    public AudioClip jumpSound;
    public AudioClip crashSound;
    public float jumpForce = 10;
    public float playerGravity;
    public bool isOnTheGround = true;
    public bool gameOver = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        playerRb = GetComponent<Rigidbody>();
        playerAnimation = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();
        jumpAction.Enable();
        Physics.gravity *= playerGravity;
    }

    // Update is called once per frame
    void Update()
    {
        playerJump();

    }

    //methods
    void playerJump()
    {
        //check if the player is on the ground and the game its not over
        //to trig the jump 
        if (jumpAction.triggered && isOnTheGround && !gameOver)
        {
            //jump command
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            //player not on the ground set as false
            isOnTheGround = false;
            //trigging other animation while jumping
            playerAnimation.SetTrigger("Jump_trig");
            dirtParticle.Stop();
            playerAudio.PlayOneShot(jumpSound, 0.6f);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            //method to see if the player is on the ground and stop a double jump
            isOnTheGround = true;
            //call dirt animation while on the groud
            dirtParticle.Play();
        }

        //check if the player hit an obstacle
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            //call game over console
            //if game over is true stop the move left script 
            gameOver = true;
            Debug.Log("Game Over!");
            //call animation for transition
            playerAnimation.SetBool("Death_b", true);
            playerAnimation.SetInteger("DeathType_int", 1);
            playerExplosion.Play();
            dirtParticle.Stop();
            playerAudio.PlayOneShot(crashSound, 0.6f);
        }
    }
}
