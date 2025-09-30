using UnityEngine;

public class PipeMovement : MonoBehaviour
{
    public float speed = 2f;  // Move speed

    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        // Destroy pipe when it goes off-screen
        if (transform.position.x < -10f)
        {
            Destroy(gameObject);
        }
    }
}
