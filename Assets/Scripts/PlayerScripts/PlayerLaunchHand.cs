using UnityEditor;
using UnityEngine;

public class PlayerLaunchHand : MonoBehaviour
{
    [Header("Private References")]
    // private GameObject magnet;
    // private Rigidbody magnetRigidbody;
    private StickMagnetToObject stickMagnetScript;
    private bool isGrabbing = false;

    private Transform grabbedObject;

    [Header("Public References")]
    public Transform originalGrabbedObjectParent;
    public Transform magnetOriginalPosition;
    public Transform originPoint;

    [Header("Launch Settings")]
    public float launchForce = 10f;
    public float maxLaunchDistance = 10f;

    [Header("Grabbing Settings")]
    public LayerMask grabbableLayer;

    void Awake()
    {
        // magnet = GameObject.Find("Magnet");
        // magnetRigidbody = magnet.GetComponent<Rigidbody>();
        // stickMagnetScript = magnet.GetComponent<StickMagnetToObject>();
    }

    void Start()
    {
    }

    void Update()
    {
        // if (magnet == null)
        // {
        //     return;
        // }

        // if (Input.GetMouseButtonDown(0))
        // {
        //     Debug.Log("Mouse Down pressed");
        //     TryGrab();
        // }
        // if (Input.GetMouseButtonDown(1))
        // {
        //     Debug.Log("Mouse Up released");
        //     ReleaseGrab();
        // }
    }

    void TryGrab()
    {
        if (Physics.Raycast(originPoint.transform.position, originPoint.transform.forward, out RaycastHit hit, maxLaunchDistance, grabbableLayer))
        {
            Debug.Log("Grabbing object: " + hit.collider.gameObject.name);
            // magnetRigidbody.isKinematic = false;
            // magnetRigidbody.AddForce(originPoint.transform.forward * launchForce, ForceMode.Impulse);

            // if (stickMagnetScript.isGrabSuccessful())
            // {
            //     Debug.Log("Grab successful");
            //     isGrabbing = true;
            // }
            // else
            // {
            //     Debug.Log("Grab failed");
            //     isGrabbing = false;
            // }

            // Sets grabbedObject to the hit collider's transform
            // grabbedObject = hit.collider.transform;

            // isGrabbing is set to true to indicate that we are currently grabbing an object
            // isGrabbing = true;

            // Move the magnet to the hit point and set it as a child of the grabbed object to maintain the relative position
            // magnet.transform.position = hit.point;

            // if (magnet.transform.position == hit.point)
            // {
            //     magnet.transform.SetParent(grabbedObject);

            //     // Set the hit collider's parent to the player to ensure it moves with the player
            //     hit.collider.transform.SetParent(gameObject.transform);

            //     // Make the magnet and the hit collider kinematic to prevent physics interactions while grabbing
            //     magnetRigidbody.isKinematic = false;
            //     hit.collider.transform.GetComponent<Rigidbody>().isKinematic = false;
            // }
        }
        else
        {
            Debug.Log("No grabbable object found within range");
        }
    }

    void ReleaseGrab()
    {
        if (isGrabbing)
        {
            // Return hand back to original position and make it kinematic again
            // magnetRigidbody.isKinematic = true;
            // magnet.transform.position = magnetOriginalPosition.position;
            isGrabbing = false;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawRay(originPoint.transform.position, originPoint.transform.forward * maxLaunchDistance);
    }
}
