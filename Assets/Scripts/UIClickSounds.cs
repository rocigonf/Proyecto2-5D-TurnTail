using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonClickSound : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip clickClip;
    [SerializeField, Range(0f, 1f)] float volume = 1f;

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(PlayClick);
    }

    private void PlayClick()
    {
        if (audioSource && clickClip)
            audioSource.PlayOneShot(clickClip, volume);
    }
}