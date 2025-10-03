using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public float jumpForce = 5f;   // Adjust in the Inspector
    private Rigidbody2D rb;
    public LogicScript logic;
    public bool birdisAlive = true;

    public AudioSource jump;

    void Start()
    {
        Debug.Log("BirdScript attached and running!");
        rb = GetComponent<Rigidbody2D>();
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();

    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && birdisAlive)
        {   
            // reset velocity before jump for consistent height
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            GetComponent<BirdJumpEffect>().TriggerPulse();
            jump.Play();
        }
        if (transform.position.y > 6f || transform.position.y < -6f)
        {
            logic.Gameover();
            birdisAlive = false;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.Gameover();
        birdisAlive = false;                            
    }
}
