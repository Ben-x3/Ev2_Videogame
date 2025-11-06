using UnityEngine;
using UnityEngine.UI;  // Necesario para trabajar con UI

public class StartButtonHandler : MonoBehaviour
{
    [Header("Referencias")]
    public GameManager gameManager;  // Referencia al GameManager
    public InputField player1NameInput;    // InputField para el nombre de Player 1
    public InputField player2NameInput;    // InputField para el nombre de Player 2
    public Text instructionsText;          // Texto de instrucciones, para mostrar mensajes de error
    public GameObject startMenuPanel;      // El Panel que contiene todo el menú de inicio

    void Start()
    {
        // Asegurar que el botón de inicio funcione al hacer clic
        Button startButton = GetComponent<Button>();  // Obtener el componente Button de este GameObject
        startButton.onClick.AddListener(OnStartButtonClicked);  // Asignar la función al evento OnClick
    }

    // Esta función se ejecutará cuando se haga clic en el botón de "Comenzar Juego"
    void OnStartButtonClicked()
    {
        if (gameManager == null) { Debug.LogWarning("GameManager no asignado"); return; }

        // Obtener los nombres de los jugadores desde los campos de texto
        string player1Name = player1NameInput.text;
        string player2Name = player2NameInput.text;

        // Validación: asegurarse de que ambos campos no estén vacíos
        if (string.IsNullOrWhiteSpace(player1Name) || string.IsNullOrWhiteSpace(player2Name))
        {
            if (instructionsText != null)
            {
                instructionsText.text = "¡Por favor ingresa los nombres de ambos jugadores!";
            }
            return;
        }

        // Asignar los nombres a GameManager
        gameManager.player1Name = player1Name;
        gameManager.player2Name = player2Name;

        // Ocultar el menú de inicio
        if (startMenuPanel != null)
        {
            startMenuPanel.SetActive(false);  // Esconde el panel de inicio
        }

        // Iniciar el juego
        gameManager.StartGame();
    }
}
