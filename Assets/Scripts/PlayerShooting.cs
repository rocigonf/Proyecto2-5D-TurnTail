using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("Ammo Settings")]
    [SerializeField] int currentAmmo = 6;
    [SerializeField] int maxAmmo = 6;
    [SerializeField] bool infiniteAmmo = false;

    [Header("Shooting settings")]
    [SerializeField] float bulletSpeed = 20f;
    [SerializeField] float fireRate = 0.25f;
    [SerializeField] int bulletDamage = 1;

    [SerializeField] Transform bulletSpawnPoint;
    ObjectPool bulletPool;
    [SerializeField] Transform playerModel;
    [SerializeField] AnimatorManager animatorManager;

    public HUDController hud;

    float lastShotTime = 0f;

    // [SerializeField] AudioClip shootAudioClip;
    // AudioSource audioSource;

    void Start()
    {
        bulletPool = GetComponent<ObjectPool>();

        if (!bulletPool) Debug.LogError("PlayerShooting: ObjectPool not found", this);
        if (!bulletSpawnPoint) Debug.LogError("PlayerShooting: ShootPoint not found", this);
        if (!animatorManager) animatorManager = GetComponentInChildren<AnimatorManager>();
        // audioSource = GetComponent<AudioSource>();
    }

    /// <summary>
    ///  Checks if the player can shoot based on the bullet rate and ammo availability
    /// </summary>
    /// <returns></returns>
    public bool CanShoot()
    {
        // Check if enough time has passed since the last shot and if there is ammo available or infinite ammo is enabled
        return (Time.time - lastShotTime >= fireRate) && (infiniteAmmo || currentAmmo > 0);
    }

    /// <summary>
    /// Requests a shot: validates, spends ammo and starts the animation
    /// </summary>
    public void Shoot()
    {
        if (!bulletPool || !bulletSpawnPoint) return;

        if (!CanShoot())
        {
            Debug.Log($"Can't shoot. Ammo: {currentAmmo}");
            return;
        }

        // Updates time since last shot (also blocks spam while the animation plays)
        lastShotTime = Time.time;

        // Reduces the ammo
        if (!infiniteAmmo) currentAmmo--;

        animatorManager.PlayShoot();
        hud.UseBullet();
        Invoke(nameof(SpawnBullet), 0.25f);
    }

    /// <summary>
    /// Creates the bullet. Called by the Animation Event in the Shoot/Attack clip
    /// </summary>
    public void SpawnBullet()
    {
        // Direction the player is facing (falls back to the spawn point if no model is assigned)
        Transform facing = playerModel ? playerModel : bulletSpawnPoint;
        Vector3 shootDirection = facing.forward;

        // Gets a bullet from the bullet pool and locates the bullet spawn position and rotation
        GameObject bullet = bulletPool.GetObjectFromPool();
        if (!bullet)
        {
            Debug.LogWarning("Pool returned null bullet");
            return;
        }
        bullet.transform.position = bulletSpawnPoint.position;
        bullet.transform.rotation = Quaternion.LookRotation(shootDirection);
        bullet.SetActive(true);

        // Set the bullet's speed and movement
        Rigidbody bulletRigidbody = bullet.GetComponent<Rigidbody>();
        bulletRigidbody.linearVelocity = shootDirection * bulletSpeed;

        // Plays shooting sound
        // audioSource.Stop();
        // audioSource.PlayOneShot(shootAudioClip);
    }


    public bool Reload()
    {
        if (currentAmmo >= maxAmmo) return false;

        currentAmmo = maxAmmo;
        hud.Reload();
        Debug.Log("Reloaded! Ammo: " + currentAmmo);

        return true;
    }
}