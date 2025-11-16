using UnityEngine;

public class PinballFlipper : MonoBehaviour
{
    [Header("Flipper Settings")]
    public float flipAngle = 45f;
    public float flipTime = 0.1f;
    public float returnTime = 0.2f;
    public float launchForce = 800f; // Strong force
    
    private Quaternion startRotation;
    private Quaternion endRotation;
    private bool isFlipping = false;
    private bool isReturning = false;
    private float flipTimer = 0f;

    void Start()
    {
        startRotation = transform.rotation;
        endRotation = startRotation * Quaternion.Euler(flipAngle, 0, 0);
        Debug.Log("Flipper Ready! Press SPACE to flip.");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartFlip();
        }
        
        if (Input.GetKeyUp(KeyCode.Space))
        {
            StartReturn();
        }
        
        if (isFlipping)
        {
            flipTimer += Time.deltaTime;
            float progress = flipTimer / flipTime;
            transform.rotation = Quaternion.Slerp(startRotation, endRotation, progress);
            
            if (progress >= 1f)
            {
                isFlipping = false;
                flipTimer = 0f;
            }
        }
        
        if (isReturning)
        {
            flipTimer += Time.deltaTime;
            float progress = flipTimer / returnTime;
            transform.rotation = Quaternion.Slerp(endRotation, startRotation, progress);
            
            if (progress >= 1f)
            {
                isReturning = false;
                flipTimer = 0f;
            }
        }
    }

    void StartFlip()
    {
        if (!isFlipping && !isReturning)
        {
            isFlipping = true;
            isReturning = false;
            flipTimer = 0f;
        }
    }

    void StartReturn()
    {
        if (!isReturning)
        {
            isReturning = true;
            isFlipping = false;
            flipTimer = 0f;
        }
    }

   void OnCollisionEnter(Collision collision)
{
    Debug.Log("Flipper hit something: " + collision.gameObject.name);
    
    Rigidbody ballRb = collision.gameObject.GetComponent<Rigidbody>();
    if (ballRb != null)
    {
        Debug.Log("Ball detected! Applying force: " + launchForce);
        
        // Straight into the pinball table (Z-direction)
        Vector3 launchDirection = Vector3.forward;
        
        // Apply strong force to ball
        ballRb.AddForce(launchDirection * launchForce, ForceMode.Impulse);
        
        Debug.Log("Ball launched straight into table! Direction: " + launchDirection);
        Debug.Log("Ball velocity: " + ballRb.velocity);
    }
}
    // === END OF COLLISION CODE ===
}