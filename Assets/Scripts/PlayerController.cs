using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public enum PlayerId { P1, P2 }
    public PlayerId player = PlayerId.P1;

    [Header("Movimiento")]
    public float moveSpeed = 8f;
    public float maxSpeed = 8f;
    public float acceleration = 30f;

    [Header("Empuje/Choques")]
    public float knockbackMultiplier = 1.0f; // por si luego quieres variarlo

    private Rigidbody rb;
    private Vector3 inputDir;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Lectura de input según jugador
        float h = 0f, v = 0f;

        if (player == PlayerId.P1)
        {
            h = (Input.GetKey(KeyCode.A) ? -1f : 0f) + (Input.GetKey(KeyCode.D) ? 1f : 0f);
            v = (Input.GetKey(KeyCode.S) ? -1f : 0f) + (Input.GetKey(KeyCode.W) ? 1f : 0f);
        }
        else
        {
            h = (Input.GetKey(KeyCode.J) ? -1f : 0f) + (Input.GetKey(KeyCode.L) ? 1f : 0f);
            v = (Input.GetKey(KeyCode.K) ? -1f : 0f) + (Input.GetKey(KeyCode.I) ? 1f : 0f);
        }

        inputDir = new Vector3(h, 0f, v).normalized;

        // Rotación suave hacia la dirección de movimiento (si se mueve)
        if (inputDir.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(inputDir, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 0.2f);
        }
    }

    void FixedUpdate()
    {
        // Acelera hacia la dirección de input
        Vector3 desiredVelocity = inputDir * moveSpeed;
        Vector3 velocityChange = desiredVelocity - rb.linearVelocity;
        velocityChange.y = 0f; // no acelerar en Y

        // Limitar el cambio por aceleración
        Vector3 accelStep = Vector3.ClampMagnitude(velocityChange, acceleration * Time.fixedDeltaTime);
        rb.AddForce(accelStep, ForceMode.VelocityChange);

        // Clamp de velocidad horizontal
        Vector3 flatVel = rb.linearVelocity; flatVel.y = 0f;
        if (flatVel.magnitude > maxSpeed)
        {
            flatVel = flatVel.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(flatVel.x, rb.linearVelocity.y, flatVel.z);
        }
    }

    // Punto de extensión: recibir empuje de proyectiles
    public void ApplyKnockback(Vector3 force)
    {
        rb.AddForce(force * knockbackMultiplier, ForceMode.Impulse);
    }
}
