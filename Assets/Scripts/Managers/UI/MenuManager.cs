using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public GameObject gameTitle;
    public GameObject buttonMenu;

    [Header("Menu Play Game")]
    public GameObject Play;
    public Button PlayBtn;

    [Header("Menu Settings")]
    public GameObject Settings;
    public Button SettingsBtn;

    [Header("Menu Credits")]
    public GameObject Credits;
    public Button CreditsBtn;

    void Start()
    {
        if (PlayBtn != null)
            PlayBtn.onClick.AddListener(PlayGame);

        if (SettingsBtn != null)
            SettingsBtn.onClick.AddListener(OpenSettings);

        if (CreditsBtn != null)
            CreditsBtn.onClick.AddListener(OpenCredits);
    }

    /// <summary>
    /// Function to open the select level panel
    /// </summary>
    public void PlayGame()
    {
        OpenPanel(Play);
    }

    /// <summary>
    /// Function to open the game settings panel
    /// </summary>
    public void OpenSettings()
    {
        OpenPanel(Settings);
    }

    /// <summary>
    /// Function to open the game credits panel
    /// </summary>
    public void OpenCredits()
    {
        OpenPanel(Credits);
    }

    /// <summary>
    /// Function to load the selected level
    /// </summary>
    public void GoToLevel(int level)
    {
        SceneManager.LoadScene($"Level{level}");
    }

    /// <summary>
    /// Function to load the Main Menu
    /// </summary>
    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    /// <summary>
    /// Closes the game.
    /// </summary>
    public void ExitGame()
    {
        Application.Quit();
    }

    /// <summary>
    /// Opens a panel if it has been assigned. Disables UI while panel is open.
    /// </summary>
    /// <param name="panel"></param>
    void OpenPanel(GameObject panel)
    {
        if (panel == null)
        {
            Debug.Log($"{name}: panel is not assigned", this);
            return;
        }

        panel.SetActive(true);
        DisableUI();
    }

    /// <summary>
    /// Disables the UI while a panel is open for a cleaner look.
    /// </summary>
    void DisableUI()
    {
        if (gameTitle != null)
            gameTitle.SetActive(false);

        if (buttonMenu != null)
            buttonMenu.SetActive(false);
    }
}