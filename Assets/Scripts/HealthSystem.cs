using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HealthSystem : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float deathDelay = 1f;

    [Header("Invulnerability")]
    [SerializeField] private float invulnerabilityDuration = 1f;
    [SerializeField] private float blinkInterval = 0.1f;

    [SerializeField] AnimatorManager animatorManager;

    // [Header("Audio Settings")]
    // [SerializeField] private AudioClip deathAudioClip;
    // [SerializeField] private AudioClip hitAudioClip;

    // [Header("Particle Systems")]
    // [SerializeField] private ParticleSystem deathParticleSystem;

    public HUDController hud;
    private Renderer[] renderers;
    private bool isInvulnerable;
    public int currentHealth;
    private bool isDead;

    [SerializeField] AudioClip hurtAudioClip;
    AudioSource audioSource;

    void Awake()
    {
        currentHealth = maxHealth;
        renderers = GetComponentsInChildren<Renderer>();
        if (!animatorManager) animatorManager = GetComponentInChildren<AnimatorManager>();
        audioSource = GetComponent<AudioSource>();
    }

    /// <summary>
    /// If a player is hit, they lose one health point, plays the hit audio and starts the invulnerability period. 
    /// If the player's health equals to 0, it calls Death() method.
    /// </summary>
    /// <param name="amount"></param>
    public void TakeDamage(int amount)
    {
        if (isDead || isInvulnerable) return;

        currentHealth = Mathf.Max(currentHealth - amount, 0);
        animatorManager.PlayHurt();
        audioSource.Stop();
        audioSource.PlayOneShot(hurtAudioClip);

        if (CompareTag("Player"))
        {
            hud.TakeDamage();
        }

        if (currentHealth == 0)
        {
            Death();
            return; // Avoids blinking after dying
        }

        // AudioSource.PlayClipAtPoint(hitAudioClip, transform.position);
        Debug.Log("Entity hit. Current health: " + currentHealth);
        if (gameObject.tag == "Player" || gameObject.tag == "Enemy")
        {
            StartInvulnerability();
        }
    }

    /// <summary>
    /// After the entity's health points equals 0, plays death particle and sounds. 
    /// Then destroys the object and reloads the current scene.
    /// </summary>
    void Death()
    {
        CancelInvoke();
        isDead = true;

        // if (deathParticleSystem)
        // {
        //     Instantiate(deathParticleSystem, transform.position, Quaternion.identity);
        // }

        // if (deathAudioClip)
        // {
        //     AudioSource.PlayClipAtPoint(deathAudioClip, transform.position);
        // }

        Debug.Log("Entity destroyed");

        if (CompareTag("Player"))
        {
            // Hides the player and reloads the scene after the delay
            foreach (var r in renderers) r.enabled = false;
            Invoke(nameof(ReloadScene), deathDelay);
        }
        else
        {
            // Enemies and other entities are destroyed when killed
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Starts the invulnerability period
    /// </summary>
    void StartInvulnerability()
    {
        isInvulnerable = true;
        // Invokes the blinking effect and repeats it as long as the period lasts
        InvokeRepeating(nameof(ToggleRenderers), 0f, blinkInterval);

        // Calls the end of the effect after its duration
        Invoke(nameof(EndInvulnerability), invulnerabilityDuration);
    }

    /// <summary>
    /// Ends the invulnerability period by restoring the renderers and boolean
    /// </summary>
    void EndInvulnerability()
    {
        CancelInvoke(nameof(ToggleRenderers));
        foreach (var r in renderers)
        {
            r.enabled = true;
        }
        isInvulnerable = false;
    }

    /// <summary>
    /// Toggles the player's renderers for the invincibility blink
    /// </summary>
    void ToggleRenderers()
    {
        foreach (var r in renderers)
        {
            r.enabled = !r.enabled;
        }
    }

    /// <summary>
    /// Reloads the current scene
    /// </summary>
    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}