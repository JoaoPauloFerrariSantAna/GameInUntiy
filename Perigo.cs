using UnityEngine;

public class Perigo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Vector3 rotation;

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
        if (collision.gameObject.CompareTag("Player"))
        {
            GameObject.Destroy(collision.gameObject);
        }

        if (collision.gameObject.CompareTag("Island"))
        {
            GameObject.Destroy(gameObject);
        }
    }
}
