using UnityEngine;

public class SueloInfinito : MonoBehaviour
{
    public float tamanoSuelo = 1000f;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger activado por: " + other.name);

        if (other.CompareTag("Pelota"))
        {
            Debug.Log("La pelota tocó el trigger. Moviendo suelo...");

            transform.parent.position += new Vector3(
                0,
                0,
                tamanoSuelo * 2
            );

            Debug.Log("Nueva posición del suelo: " + transform.parent.position);
        }
        else
        {
            Debug.Log("El objeto NO es la pelota.");
        }
    }
}
