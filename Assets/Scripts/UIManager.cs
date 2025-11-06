using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("HUD Elements")]
    public GameObject hudRoot;
    public TextMeshProUGUI txtP1Name;
    public TextMeshProUGUI txtP2Name;
    public TextMeshProUGUI txtP1Score;
    public TextMeshProUGUI txtP2Score;
    public TextMeshProUGUI txtCenterMessage;

    [Header("Nombres predeterminados")]
    public string player1DisplayName = "Player 1";
    public string player2DisplayName = "Player 2";

    public void InitNames()
    {
        if (txtP1Name) txtP1Name.text = player1DisplayName;
        if (txtP2Name) txtP2Name.text = player2DisplayName;
    }

    public void SetScores(int p1, int p2)
    {
        if (txtP1Score) txtP1Score.text = p1.ToString();
        if (txtP2Score) txtP2Score.text = p2.ToString();
    }

    public void SetCenterMessage(string msg)
    {
        if (txtCenterMessage) txtCenterMessage.text = msg;
    }

    public void ClearCenterMessage()
    {
        if (txtCenterMessage) txtCenterMessage.text = "";
    }

    public void ShowHUD(bool visible)
    {
        if (hudRoot != null)
            hudRoot.SetActive(visible);
    }
}
