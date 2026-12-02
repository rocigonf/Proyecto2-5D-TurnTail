using UnityEngine;

public class PauseManager : MonoBehaviour 
{
    [SerializeField] GameObject pauseMenu = null;
    bool isPaused;
    void Update()
    {
        if (SOManagerInput.WasPressed("Pause"))
        {
            isPaused = !isPaused;
            Time.timeScale = isPaused ? 0 : 1;
            pauseMenu.SetActive(isPaused);
        }
    }
}
