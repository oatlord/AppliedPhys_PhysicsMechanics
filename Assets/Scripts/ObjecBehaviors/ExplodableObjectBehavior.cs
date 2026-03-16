using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ExplodableObjectBehavior : MonoBehaviour
{
    [Header("Explosion Physics Settings")]
    public float explosionForce = 10f;
    public float explosionRadius = 5f;
    public float upwardsModifier = 1f;

    [Header("Audio Settings")]
    public AudioSource explosionAudioSource;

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
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Pushable"))
        {
            rb.AddExplosionForce(explosionForce, transform.position, explosionRadius, upwardsModifier, ForceMode.Impulse);
            explosionAudioSource.PlayOneShot(explosionAudioSource.clip);
        }
    }
}
