using UnityEngine;
using UnityEngine.UI;

public class UIClickSounds : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clickClip;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;

    void Start()
    {
        // true = also includes buttons inside inactive objects (like a closed Settings panel)
        foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            button.onClick.AddListener(PlayClick);
        }
    }

    private void PlayClick()
    {
        if (audioSource && clickClip)
            audioSource.PlayOneShot(clickClip, volume);
    }
}