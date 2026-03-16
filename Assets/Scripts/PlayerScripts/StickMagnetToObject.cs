using UnityEngine;

public class StickMagnetToObject : MonoBehaviour
{
    private Rigidbody magnetRigidbody;
    bool grabSuccess;

    [Header("Public References")]
    public Transform parentBody;

    void Awake() 
    {
        magnetRigidbody = GetComponent<Rigidbody>();
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(grabSuccess);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Grabbable"))
        {
            HingeJoint hingeJoint = gameObject.AddComponent<HingeJoint>();
            hingeJoint.connectedBody = collision.gameObject.GetComponent<Rigidbody>();

            magnetRigidbody.mass = 0.00001f;
            magnetRigidbody.freezeRotation = true;
            magnetRigidbody.velocity = Vector3.zero;
            gameObject.GetComponent<Collider>().material.bounciness = 0f;

            // collision.gameObject.transform.SetParent(gameObject.transform);

            magnetRigidbody.isKinematic = true;
            grabSuccess = true;
        }
    }

    // void OnCollisionExit(Collision collision)
    // {
    //     if (collision.gameObject.CompareTag("Grabbable"))
    //     {
    //         Destroy(gameObject.GetComponent<HingeJoint>());

    //         magnetRigidbody.mass = 1f;
    //         magnetRigidbody.freezeRotation = false;
    //         gameObject.GetComponent<Collider>().material.bounciness = 0.5f;

    //         grabSuccess = false;
    //         Debug.Log("Retrieving magnet.");
    //     }
    // }

    public bool isGrabSuccessful()
    {
        return grabSuccess;
    }
}
