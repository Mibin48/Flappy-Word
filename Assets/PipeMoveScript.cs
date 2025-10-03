using UnityEngine;

public class PipeMovement : MonoBehaviour
{
    public float speed = 2f;                // Horizontal movement speed
    public bool moveVertically = false;     // Enable vertical movement if score > 10
    public float verticalSpeed = 2f;        // Speed of vertical oscillation
    public float verticalAmount = 1f;       // Amplitude of up-and-down motion

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Move left
        transform.position += Vector3.left * speed * Time.deltaTime;

        // If enabled, add vertical motion
        if (moveVertically)
        {
            float newY = startPos.y + Mathf.Sin(Time.time * verticalSpeed) * verticalAmount;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }

        // Destroy pipe when it goes off-screen
        if (transform.position.x < -10f)
        {
            Destroy(gameObject);
        }
    }
}
