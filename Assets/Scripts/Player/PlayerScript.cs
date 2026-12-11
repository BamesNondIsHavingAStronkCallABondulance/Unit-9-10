using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour
{
    public SpriteRenderer sr;
    public Rigidbody2D rb;
    public Animator animator;
    public AimScript aimScript;
    public PlayerInfo playerInfo;
    public TMP_Text healthText;

    public Vector2 playerRespawnPoint = new Vector2(-2, -2);
    PlayerStateMachine sm;

    public InputAction interactAction;
    public InputAction resetAction;
    public InputAction jumpAction;

    public InputActionReference moveAction;

    public GameObject missile;
    float shootTimer = 2f;
    public float health = 100;

    public float walkSpeed = 3f;
    public float currentMoveSpeed;
    public bool grounded;

    private void Start()
    {


        sm = new PlayerStateMachine(this); //"this" means - pass a reference of this script (player script) to the statemachine
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        sm.Init(sm.runState); //this will be the first state to run 

        interactAction = InputSystem.actions.FindAction("Interact");
        resetAction = InputSystem.actions.FindAction("Next");
        jumpAction = InputSystem.actions.FindAction("Jump");

        currentMoveSpeed = walkSpeed;
    }

    private void Update()
    {
        healthText.text = ("Health: " + health);//.ToString();

        playerInfo.playerPosition = transform;
        sm.Update();

        rb.linearVelocityY -= Time.deltaTime;

        if(shootTimer <= 0)
        {
            if (aimScript.aiming)
            {
                InstantiateMissile();

                shootTimer = 0.5f;
            }
        }
        else
        {
            shootTimer -= Time.deltaTime;
        }

        CheckForDeath();
        //UIscript.ui.DrawText("Current state= " + sm.currentState + "  Last state= " + sm.lastState);

    }

    private void FixedUpdate()
    {
        //do not put any of your own methods here - they go in the state files
        sm.FixedUpdate();
    }

    //add your additional collision handling here
    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Ground")
        {
            grounded = true;
        }

        sm.currentState.OnCollisionEnter2D(collision);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        sm.currentState.OnTriggerEnter2D(collision);
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        sm.currentState.OnTriggerExit2D(collision);
    }

    public void JumpButton()
    {
        sm.ChangeState(sm.jumpState);
    }

    void InstantiateMissile()
    {
        GameObject clone;
        clone = Instantiate(missile, transform.position, transform.rotation);
        Rigidbody2D cloneRB = clone.GetComponent<Rigidbody2D>();
        cloneRB.linearVelocity = new Vector2(aimScript.missileXVel, aimScript.missileYVel);
        //cloneRB.rotation = 

        cloneRB.transform.position = new Vector3(transform.position.x + 1, transform.position.y + 1.5f);
    }

    void CheckForDeath()
    {
        if(health <= 0)
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}
