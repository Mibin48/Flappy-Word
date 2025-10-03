using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 2f;
    private float timer = 0f;

    public float minY = -2f;
    public float maxY = 2f;

    public LogicScript logic;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            SpawnPipe();
            timer = 0f;
        }
    }

    private void SpawnPipe()
{
    Vector3 spawnPos = transform.position;
    spawnPos.y = Random.Range(minY, maxY);

    GameObject newPipe = Instantiate(pipe, spawnPos, transform.rotation);

    // Enable vertical motion if score > 10
    PipeMovement movement = newPipe.GetComponent<PipeMovement>();
    if (logic != null && logic.playerScore > 8 && movement != null)
    {
        movement.moveVertically = true;
    }
}

}
