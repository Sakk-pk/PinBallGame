using UnityEngine;

public class BumperWall : MonoBehaviour
{
    public float force = 30.0f;
    
    void OnCollisionEnter(Collision collision)
    {
        Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Get the collision normal (direction perpendicular to the wall)
            Vector3 collisionNormal = collision.contacts[0].normal;
            
            // Apply force in the reflection direction
            rb.AddForce(collisionNormal * force, ForceMode.Impulse);
        }
    }
}