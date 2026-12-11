using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;

public class KiHunterScript : MonoBehaviour
{
    public SpriteRenderer sr;
    public Rigidbody2D rb;
    public Animator animator;

    public PlayerInfo playerReferenceSO;
    KiHunterStateMachine sm;

    public GameObject acid;

    public float health = 5f;
    public float walkSpeed = 3f;
    public float currentMoveSpeed;
    public bool grounded;

    private void Start()
    {
        sm = new KiHunterStateMachine(this);
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        sm.Init(sm.kiIdleState); //this will be the first state to run 

        currentMoveSpeed = walkSpeed;
    }

    private void Update()
    {
        Debug.Log(health);
        CheckForDeath();

        sm.Update();
        rb.linearVelocityY -= Time.deltaTime;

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
        if (collision.gameObject.tag == "Ground")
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

    public void InstantiateAcid()
    {
        GameObject clone;
        clone = Instantiate(acid, transform.position, transform.rotation);
        Rigidbody2D cloneRB = clone.GetComponent<Rigidbody2D>();

        float distX = playerReferenceSO.playerPosition.transform.position.x - transform.position.x;
        float distY = playerReferenceSO.playerPosition.transform.position.y - transform.position.y;
        cloneRB.linearVelocity = new Vector2(distX * 3, distY * 3);

        cloneRB.transform.position = new Vector2(transform.position.x, transform.position.y + 1f);
    }

    void CheckForDeath()
    {
        if(health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
