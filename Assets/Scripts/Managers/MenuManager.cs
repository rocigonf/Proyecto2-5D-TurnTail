using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject Settings;
    public GameObject Credits;

    [Header("Menu Buttons")]
    public Button SettingsBtn;
    public Button CreditsBtn;


    void Start()
    {
        SettingsBtn.onClick.AddListener(OpenSettings);
        CreditsBtn.onClick.AddListener(OpenCredits);
    }
    public void PlayGame()
    {
        SceneManager.LoadScene("ChooseLevel");
    }

    public void GoToLevel(int level)
    {
        SceneManager.LoadScene($"Level{level}");
        //Debug.Log($"Going to level {level}");
    }

    public void OpenSettings()
    {
        Debug.Log("Open settings clicked");
        Settings.SetActive(true);
    }

    public void OpenCredits()
    {
        Debug.Log("Open credits clicked");
        Credits.SetActive(true);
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
}