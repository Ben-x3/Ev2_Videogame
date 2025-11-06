using UnityEngine;

public class KillZone : MonoBehaviour
{
    private GameManager gm;

    void Awake()
    {
        gm = Object.FindFirstObjectByType<GameManager>();  // Cambiado
        if (gm == null)
            Debug.LogWarning("GameManager no encontrado por KillZone.");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log($"{other.name} cayó de la arena.");
            gm?.OnPlayerFell(other.gameObject);
        }
        else if (other.CompareTag("Projectile"))
        {
            Destroy(other.gameObject);
        }
    }
}
