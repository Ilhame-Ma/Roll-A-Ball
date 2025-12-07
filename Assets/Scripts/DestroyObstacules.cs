using UnityEngine;

public class DestroyObstacules : MonoBehaviour
{
    private GameObject pelota;
    private void Awake()
    {
        pelota = GameObject.FindGameObjectWithTag("Pelota");

    }

    void Update()
    {
        if (transform.position.z < pelota.transform.position.z - 30)
        {
            Destroy(gameObject);
        }
    }
}
