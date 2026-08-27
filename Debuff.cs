using UnityEngine;

public class Debuff : MonoBehaviour
{
    public Vector3 rotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var xRotation = UnityEngine.Random.RandomRange(0.5f, 1.0f);

        rotation = new Vector3(-xRotation, UnityEngine.Random.RandomRange(0.5f, 1.0f));
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(rotation);
    }

    private void OnCollisionEnter(Collision collision)
    {
        var player = collision.gameObject.GetComponent<Player>();

        if (collision.gameObject.CompareTag("Player"))
        {
            player.SlowDown();
            GameObject.Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag("Island"))
        {
            GameObject.Destroy(gameObject);
        }
    }
}