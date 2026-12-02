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
        PlayBtn.onClick.AddListener(PlayGame);
        SettingsBtn.onClick.AddListener(OpenSettings);
        CreditsBtn.onClick.AddListener(OpenCredits);
    }
    public void PlayGame()
    {
        Play.SetActive(true);
        DisableUI();
    }

    public void GoToLevel(int level)
    {
        SceneManager.LoadScene($"Level{level}");
        //Debug.Log($"Going to level {level}");
    }

    public void OpenSettings()
    {
        Settings.SetActive(true);
        DisableUI();
    }

    public void OpenCredits()
    {
        Credits.SetActive(true);
        DisableUI();
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void ExitGame()
    {
        Application.Quit();
        //Debug.Log("Game is closing");
    }

    void DisableUI()
    {
        gameTitle.SetActive(false);
        buttonMenu.SetActive(false);
    }
}