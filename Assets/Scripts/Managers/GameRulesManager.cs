using UnityEngine;
using UnityEngine.SceneManagement;

public class GameRulesManager : MonoBehaviour
{
    [SerializeField] private float loadDelay = 2f;
    [SerializeField] private bool loadNextScene = true;

    [Header("Effects")]
    [SerializeField] private ParticleSystem victoryParticles;

    private bool reached;

    void Reset()
    {
        // The collider must be a trigger
        GetComponent<Collider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (reached || !other.CompareTag("Player")) return;
        reached = true;

        Debug.Log("Level complete!");

        // Stops the player from moving or shooting
        if (other.TryGetComponent<PlayerController>(out var controller))
            controller.enabled = false;

        // Stops the player's sliding
        if (other.TryGetComponent<Rigidbody>(out var rb))
            rb.linearVelocity = Vector3.zero;

        // Victory animation
        var anim = other.GetComponentInChildren<AnimatorManager>();
        if (anim) anim.PlayVictory();

        PlayParticles(other.transform);

        if (loadNextScene)
            Invoke(nameof(LoadNext), loadDelay);
    }

    private void PlayParticles(Transform player)
    {
        if (!victoryParticles) return;

        // Makes sure the object is active (it can start disabled in the scene)
        victoryParticles.gameObject.SetActive(true);
        victoryParticles.Play();
    }

    private void LoadNext()
    {
        int next = SceneManager.GetActiveScene().buildIndex + 1;

        // If there is no next level, goes back to the first one
        if (next >= SceneManager.sceneCountInBuildSettings) next = 0;

        SceneManager.LoadScene(next);
    }
}
