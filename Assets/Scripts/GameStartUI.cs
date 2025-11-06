using UnityEngine;
using UnityEngine.UI;

public class GameStartUI : MonoBehaviour
{
    public InputField player1Input;
    public InputField player2Input;
    public Button startButton;
    public GameObject startPanel;
    public GameObject hudCanvas;

    private GameManager gm;

    void Start()
    {
        gm = GameManager.Instance;

        if (startButton != null)
            startButton.onClick.AddListener(OnStartClicked);

        if (startPanel != null)
            startPanel.SetActive(true);

        if (hudCanvas != null)
            hudCanvas.SetActive(false);
    }

    public void OnStartClicked()
    {
        if (gm == null) gm = GameManager.Instance;

        gm.player1Name = string.IsNullOrEmpty(player1Input.text) ? "Player 1" : player1Input.text;
        gm.player2Name = string.IsNullOrEmpty(player2Input.text) ? "Player 2" : player2Input.text;

        if (hudCanvas != null)
            hudCanvas.SetActive(true);

        if (startPanel != null)
            startPanel.SetActive(false);

        gm.StartGame();
    }

    public void ShowMenu()
    {
        if (startPanel != null)
            startPanel.SetActive(true);

        if (hudCanvas != null)
            hudCanvas.SetActive(false);
    }
}
