using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 2f;
    private float timer = 0f;

    public float minY = -2f;
    public float maxY = 2f;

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
        spawnPos.y = Random.Range(minY, maxY);  // ✅ only 2 arguments
        Instantiate(pipe, spawnPos, transform.rotation);
    }
}
