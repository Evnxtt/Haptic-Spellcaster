using UnityEngine;
using UnityEngine.InputSystem;

public class WindWand : MonoBehaviour
{
    [Header("Projectile Settings")]
    public GameObject projectilePrefab;
    public Transform castPoint;
    public float projectileSpeed = 20f;
    public float projectileLifetime = 5f;

    [Header("Audio")]
    public AudioClip clip;
    private AudioSource source;

    void Start()
    {
        source = GetComponent<AudioSource>();
    }

    public void CastProjectile()
    {
        // Spawn projectile
        GameObject projectile = Instantiate(
            projectilePrefab,
            castPoint.position,
            castPoint.rotation
        );

        // Ambil Rigidbody
        Rigidbody rb = projectile.GetComponent<Rigidbody>();

        // Play sound
        if (source != null && clip != null)
        {
            source.PlayOneShot(clip);
        }

        // Kasih kecepatan ke projectile
        if (rb != null)
        {
            rb.linearVelocity = castPoint.forward * projectileSpeed;
        }

        // Hancurkan setelah beberapa detik
        Destroy(projectile, projectileLifetime);
    }
}