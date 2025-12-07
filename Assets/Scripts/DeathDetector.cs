using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathDetector : MonoBehaviour
{
    private void OnCollisionEnter(Collision col)
    {
        if (col.collider.CompareTag("Obstaculo"))
        {
            SceneManager.LoadScene("LevelsGameScene");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstaculo"))
        {
            SceneManager.LoadScene("LevelsGameScene");
        }
    }
}