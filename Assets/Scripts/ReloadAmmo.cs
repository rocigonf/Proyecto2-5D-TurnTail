
using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    private PlayerShooting playerShooting;
    private bool playerNearby;

    void Update()
    {
        if (playerNearby && SOManagerInput.WasPressed("Reload"))
        {
            if (playerShooting != null)
            {
                if (playerShooting.Reload())
                {
                    Destroy(gameObject);
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerShooting = other.GetComponent<PlayerShooting>();
            playerNearby = playerShooting != null;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            playerShooting = null;
        }
    }
}
