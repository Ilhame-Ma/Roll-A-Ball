using UnityEngine;

[RequireComponent(typeof(PlayerHealth))]
public class PlayerCollision : MonoBehaviour
{
    PlayerHealth health;

    void Start()
    {
        health = GetComponent<PlayerHealth>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Obstaculo"))
        {
            health.QuitarVida();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstaculo"))
        {
            health.QuitarVida();
        }
        else if (other.CompareTag("Moneda"))
        {
            if (CoinManager.instance != null)
                CoinManager.instance.AddCoins(1);

            Destroy(other.gameObject);
        }
    }
}
