using UnityEngine;

public class PlayerBehaviour : MonoBehaviour
{
    public float jumpForce = 7f;
    private Rigidbody rb;
    private bool isAlive = true;
    private float deathTime = -1f;
    private float deathCooldown = 0.05f; // 0.05 seconds grace period
    
    private GameManager gameManager;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        gameManager = FindObjectOfType<GameManager>();
    }
    
    void Update()
    {
        if (isAlive && Input.GetMouseButtonDown(0))
        {
            Jump();
        }
    }
    
    void Jump()
    {
        rb.velocity = Vector3.zero;
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }
    
    void OnCollisionEnter(Collision collision)
    {
        if (isAlive && (collision.gameObject.CompareTag("Ground") || 
                       collision.gameObject.CompareTag("Pipe")))
        {
            // Record exact death time
            deathTime = Time.time;
            isAlive = false;
            
            // Notify GameManager
            if (gameManager != null)
            {
                gameManager.GameOver();
            }
            
            Debug.Log("Died at time: " + deathTime);
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        // Check if we're alive AND haven't just died
        bool justDied = (Time.time - deathTime) < deathCooldown;
        
        if (isAlive && !justDied && other.CompareTag("ScoreZone"))
        {
            if (gameManager != null)
            {
                gameManager.AddScore(1);
            }
            
            other.gameObject.SetActive(false);
        }
    }
}