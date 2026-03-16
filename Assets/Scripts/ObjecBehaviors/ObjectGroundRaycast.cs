using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ObjectGroundRaycast : MonoBehaviour
{
    [Header("Ground Check Settings")]
    public float groundRaycastLength = 1.5f;

    [Header("RigidBody Default Settings")]
    [Tooltip("Default drag value for the object when not on icy ground.")]
    public float dragSettings = 30f;

    // Setters and Getters
    public float SlideSpeed { get; set; } = 1.5f;
    public bool IsOnIcyGround { get; private set; }

    // Private References
    private Rigidbody rb;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hitInfo, groundRaycastLength))
        {
            if (hitInfo.collider.CompareTag("Ice"))
            {
                Debug.Log("Object on icy ground.");
                IsOnIcyGround = true;
                rb.drag = 0f;
            }
            else
            {
                Debug.Log("Object not on icy ground.");
                IsOnIcyGround = false;
                rb.drag = dragSettings;
            }
        }
    }
}
