using UnityEngine;

public class ArrowIndicator : MonoBehaviour
{
    [Header("Referencias")]
    public Transform player;  // El jugador
    public Camera playerCamera; // La cámara del jugador
    public Transform arrowContainer; // Contenedor que mantiene la flecha (para moverla alrededor del jugador)

    private Transform arrowTransform;

    void Start()
    {
        // Obtener el componente transform de la flecha para manipularlo
        arrowTransform = transform;
    }

    void Update()
    {
        // La flecha gira alrededor del jugador, de acuerdo con la rotación de la cámara
        RotateArrowAroundPlayer();
    }

    void RotateArrowAroundPlayer()
    {
        // Obtener la dirección en la que el jugador está mirando
        Vector3 directionToTarget = player.position - playerCamera.transform.position;

        // Calcular el ángulo en el que debe rotar la flecha en el eje Y
        float angle = Mathf.Atan2(directionToTarget.x, directionToTarget.z) * Mathf.Rad2Deg;

        // Establecer la rotación de la flecha para que apunte hacia la dirección del jugador
        arrowContainer.rotation = Quaternion.Euler(0, angle, 0); // Esto rota el contenedor que mueve la flecha
    }
}
