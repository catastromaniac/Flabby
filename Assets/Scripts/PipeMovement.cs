using UnityEngine;

public class PipeMovement : MonoBehaviour
{
    public float speed = 5f;
    public float leftBound = -15f;
    private bool shouldMove = true;
    
    void Update()
    {
        if (!shouldMove) return;
        
        transform.position += Vector3.left * speed * Time.deltaTime;
        
        if (transform.position.x < leftBound)
        {
            Destroy(gameObject);
        }
    }
    public void StopMoving()
    {
        shouldMove = false;
    }
}