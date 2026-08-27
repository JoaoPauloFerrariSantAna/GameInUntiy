using UnityEngine;

public class Player : MonoBehaviour
{
    public float forceMultiplier = 4.0f;
    public float maximumVelocity = 5f;
    private Rigidbody rb;

    private const float limitForSpeed = 0.5f;

    private void SetDefaultSpeed(Rigidbody body)
    {
        var horizontalInput = Input.GetAxis("Horizontal");
        body.AddForce(new Vector3(horizontalInput * forceMultiplier, 0, 0));
    }

    public void SlowDown()
    {
        var body = GetComponent<Rigidbody>();

        if (this.forceMultiplier <= limitForSpeed)
        {
            this.SetDefaultSpeed(body);
            return;
        }

        this.forceMultiplier -= 0.1f;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        var body = GetComponent<Rigidbody>();

        if (body.linearVelocity.magnitude <= maximumVelocity )
        {
            this.SetDefaultSpeed(body);
        }
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Perigo"))
        {
            Destroy(gameObject);
        }
    }
}