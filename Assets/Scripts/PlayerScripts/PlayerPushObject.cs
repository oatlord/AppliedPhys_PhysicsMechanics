using UnityEngine;

public class PlayerPushObject : MonoBehaviour
{
    [Header("Private References")]
    private PlayerMovement playerMovementScript;

    // DEBUG
    // private bool isCollidingWithPushable = false;

    void Awake()
    {
        playerMovementScript = GetComponent<PlayerMovement>();
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Debug.Log("Is colliding with pushable: " + isCollidingWithPushable);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Pushable"))
        {
            Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
            ObjectGroundRaycast objRaycast = collision.gameObject.GetComponent<ObjectGroundRaycast>();
            bool isOnIcyGround = objRaycast != null && objRaycast.IsOnIcyGround;
            if (rb != null)
            {
                Vector3 pushDirection = playerMovementScript.LastMoveDirection; // Push in the direction the player is facing
                if (isOnIcyGround)
                {
                    // if (playerMovementScript.InputMagnitude < 0.255f)
                    // {
                        // pushDirection *= playerMovementScript.InputMagnitude; // Scale push force by input magnitude for sliding on ice
                        rb.AddForce(Vector3.Lerp(pushDirection, Vector3.zero, Time.deltaTime * objRaycast.SlideSpeed), ForceMode.Impulse); // Smooth sliding on ice
                    // }
                    // pushDirection *= objRaycast.SlideSpeed;
                } else
                {
                    // objRaycast.SlideSpeed = 0f; // Reset slide speed when not on ice
                    rb.AddForce(pushDirection, ForceMode.Impulse); // Adjust the force as needed
                }
                Debug.Log("Pushed object: " + collision.gameObject.name);
            }
        }
    }
}
