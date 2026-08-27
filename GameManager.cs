using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject perigoPrefab;
    public GameObject debuffPrefab;

    private const float defaultY = 22.0f;
    private const float defaultZ = -4.54f;

    void Start()
    {
        InvokeRepeating("SpawnPerigo", 3.0f, 1f);
        InvokeRepeating("SpawnDebuffSpeed", 1.0f, 5.0f);
    }

    private void SpawnPerigo()
    {
        var perigosToSpawn = UnityEngine.Random.Range(1, 3);

        for (int i = 0; i < perigosToSpawn; i++)
        {
            var x = UnityEngine.Random.Range(-11.6f, 1.5f);
            var damping = UnityEngine.Random.Range(0f, 3f);
            var perigo = Instantiate(
                perigoPrefab,
                new Vector3(x, defaultY, defaultZ),
                Quaternion.identity
            );

            perigo.GetComponent<Rigidbody>().linearDamping = damping;
        }
    }

    private void SpawnDebuffSpeed()
    {
            var x = UnityEngine.Random.Range(-11.6f, 1.5f);
            //var damping = UnityEngine.Random.Range(0f, 3f);
            Instantiate(
                debuffPrefab,
                new Vector3(x, defaultY, defaultZ),
                Quaternion.identity
            );
    }
}