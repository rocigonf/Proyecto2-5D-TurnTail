using UnityEngine;

public class ClosePanelManager : MonoBehaviour
{
    [SerializeField] private GameObject menuPanel; // Menu you want to close
    [SerializeField] private GameObject gameTitle; // Optional: Game title (only useful in main menu)
    [SerializeField] private GameObject buttonMenu; // Optional: Menu you want to activate again

    /// <summary>
    /// Function for the "Close" button in panels
    /// </summary>
    public void Close()
    {
        if (menuPanel != null)
            menuPanel.SetActive(false);
        EnableUI();
    }

    /// <summary>
    /// Enables back the UI after closing a panel
    /// </summary>
    void EnableUI()
    {
        if (gameTitle != null)
            gameTitle.SetActive(true);
        if (buttonMenu != null)
            buttonMenu.SetActive(true);
    }
}