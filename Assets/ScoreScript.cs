using UnityEngine;

public class ScoreScript : MonoBehaviour
{
    public LogicScript logic;

    void Start()
    {
        // Find the LogicScript tagged as "Logic"
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // You can check if it's the bird before scoring
        if (collision.gameObject.CompareTag("Bird"))
        {
            logic.AddScore();
        }
    }
}
