
using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [Header("Bullet Images")]
    public Image[] bullets = new Image[6];

    [Header("Health Images")]
    public Image[] health = new Image[3];

    private int currentBullets = 6;
    private int currentHealth = 3;

    // Call when the player shoots
    public void UseBullet()
    {
        if (currentBullets <= 0) return;

        currentBullets--;
        bullets[currentBullets].enabled = false;
    }

    // Call when the player takes damage
    public void TakeDamage()
    {
        if (currentHealth <= 0) return;

        currentHealth--;
        health[currentHealth].enabled = false;
    }

    // Reload all 6 bullets
    public void Reload()
    {
        currentBullets = 6;

        foreach (Image bullet in bullets)
        {
            bullet.enabled = true;
        }
    }
}