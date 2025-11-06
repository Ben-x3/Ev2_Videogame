using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 20f;
    public float lifeTime = 5f;

    [Header("Knockback")]
    public float knockbackForce = 12f;
    public float upwardBoost = 0.5f;

    private Rigidbody rb;
    private Collider ownerCollider; // para ignorar colisión con quien disparó

    public void Initialize(Vector3 direction, Collider ownerCol)
    {
        ownerCollider = ownerCol;
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = direction.normalized * speed;

        if (ownerCollider != null && TryGetComponent<Collider>(out var myCol))
        {
            Physics.IgnoreCollision(myCol, ownerCollider, true);
        }

        Destroy(gameObject, lifeTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Si golpea un jugador, aplicar empuje
        if (collision.collider.CompareTag("Player"))
        {
            var pc = collision.collider.GetComponent<PlayerController>();
            if (pc != null)
            {
                // Dirección del empuje: según dirección del proyectil con un leve levantamiento
                Vector3 dir = rb.linearVelocity.normalized;
                dir.y += upwardBoost;
                pc.ApplyKnockback(dir.normalized * knockbackForce);
            }
        }

        // Destruir siempre al impactar algo (suelo, borde, jugador)
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Por si entra en KillZone
        if (other.CompareTag("KillZone"))
            Destroy(gameObject);
    }
}
