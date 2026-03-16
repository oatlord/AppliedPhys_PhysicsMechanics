using UnityEditor.Rendering;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController characterController;
    private Vector3 lastMoveDirection = Vector3.zero;
    private bool isIcy;

    [Header("Movement Settings")]
    public float slideSpeed = 1.75f;
    public float groundRaycastLength = 1.5f;
    public float speed = 5f;

    [Header("References")]
    public GameObject playerLookReference;

    private float horizontalVelocity;
    private float verticalVelocity;
    private float inputMagnitude;

    public Vector3 LastMoveDirection
    {
        get { return lastMoveDirection; }
    }

    public float InputMagnitude
    {
        get { return inputMagnitude; }
    }

    // [Header("Body Settings")]
    // public Transform playerBody; // Assign the parent Player object here
    // public Transform playerHead;

    void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (characterController == null)
        {
            return;
        }

        // Clamp to y = 1.0f to prevent falling through the floor
        // if (gameObject.transform.position.y != 1.0f)
        // {
        //     gameObject.transform.position = new Vector3(gameObject.transform.position.x, 1.0f, gameObject.transform.position.z);
        // }

        // Obtain input
        horizontalVelocity = Input.GetAxisRaw("Horizontal") * speed;
        verticalVelocity = Input.GetAxisRaw("Vertical") * speed;
        // Direction is dictated by where the playerhead is facing, not the body, to allow for strafing and backwards movement
        Vector3 moveDirection = playerLookReference.transform.right * horizontalVelocity + playerLookReference.transform.forward * verticalVelocity;

        moveDirection.y = 0f; // Ensure movement is horizontal only

        // Calculate magnitude of input for use in sliding mechanics
        inputMagnitude = Mathf.Min(new Vector3(horizontalVelocity, 0f, verticalVelocity).sqrMagnitude, 1f);

        // If there is input, store the current movement direction here (for sliding mechanics if applicable)
        if (inputMagnitude > 0.255f)
        {
            lastMoveDirection = moveDirection;
        }

        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hitInfo, groundRaycastLength))
        {
            if (hitInfo.collider.CompareTag("Ice"))
            {
                isIcy = true;
                Debug.Log("On icy ground.");
            }
            else
            {
                isIcy = false;
                Debug.Log("Not on icy ground.");
            }
        }

        if (isIcy)
        {
            moveDirection = lastMoveDirection * slideSpeed;
            // Decelerate on ice if there is no input
            if (inputMagnitude < 0.255f)
            {
                lastMoveDirection = Vector3.Lerp(lastMoveDirection, Vector3.zero, Time.deltaTime * slideSpeed);
            }
        }
        else
        {
            // Move normally if not on ice
            moveDirection *= speed;
        }

         // Prevent gravity from affecting the player
        characterController.Move(moveDirection * Time.deltaTime);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundRaycastLength);
    }
}
