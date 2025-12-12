using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnRate = 2f;
    public float heightOffset = 3f;
    private float timer = 0;

    void Update()
    {
    
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {

            SpawnPipe();
            timer = 0; // Reset timer
        }
    }
    
    void SpawnPipe()
    {
        // Calculate random Y position
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;
        float randomHeight = Random.Range(lowestPoint, highestPoint);
        
        Vector3 spawnPosition = new Vector3(transform.position.x, randomHeight, 0);
        
        Instantiate(pipePrefab, spawnPosition, Quaternion.identity);
    }
}
