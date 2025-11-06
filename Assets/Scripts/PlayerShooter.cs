using UnityEngine;

#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(AudioSource))] // 👈 Necesario para reproducir el sonido
public class PlayerShooter : MonoBehaviour
{
    public enum FireKeyMode { P1_LeftShift__P2_RightCtrl }
    public FireKeyMode fireMode = FireKeyMode.P1_LeftShift__P2_RightCtrl;

    [Header("Refs")]
    public Transform muzzle;
    public GameObject projectilePrefab;

    [Header("Audio")]
    public AudioClip shootSound;          // 🎵 Sonido de disparo
    public float shootVolume = 1.0f;      // Volumen del sonido

    [Header("Tuning")]
    public float fireCooldown = 0.25f; // Cadencia
    public float spreadAngle = 2f;     // Imprecisión mínima

    private PlayerController pc;
    private float nextFireTime = 0f;
    private Collider myCollider;
    private AudioSource audioSource;      // 🔊 Referencia al componente de audio

    void Awake()
    {
        pc = GetComponent<PlayerController>();
        myCollider = GetComponent<Collider>();
        audioSource = GetComponent<AudioSource>();

        // Configurar AudioSource por si no se configuró manualmente
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f; // 2D (para que se escuche igual en todos lados)
        audioSource.volume = shootVolume;

        if (muzzle == null)
        {
            Debug.LogWarning($"{name}: Muzzle no asignado. Asigna un Transform hijo como punto de salida.");
        }
    }

    void Update()
    {
        if (Time.time < nextFireTime) return;

        if (WantsToFire())
        {
            Fire();
            nextFireTime = Time.time + fireCooldown;
        }
    }

    bool WantsToFire()
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        var kb = Keyboard.current;
        if (kb == null) return false;

        if (pc.player == PlayerController.PlayerId.P1)
        {
            return kb.leftShiftKey.wasPressedThisFrame;
        }
        else
        {
            return kb.rightCtrlKey.wasPressedThisFrame;
        }
#else
        if (pc.player == PlayerController.PlayerId.P1)
        {
            return Input.GetKeyDown(KeyCode.LeftShift);
        }
        else
        {
            return Input.GetKeyDown(KeyCode.RightControl);
        }
#endif
    }

    void Fire()
    {
        if (projectilePrefab == null || muzzle == null) return;

        // Dirección con leve spread
        Vector3 dir = transform.forward;
        dir = Quaternion.Euler(Random.Range(-spreadAngle, spreadAngle), Random.Range(-spreadAngle, spreadAngle), 0f) * dir;

        GameObject go = Instantiate(projectilePrefab, muzzle.position, Quaternion.LookRotation(dir, Vector3.up));
        var proj = go.GetComponent<Projectile>();
        if (proj != null)
        {
            proj.Initialize(dir, myCollider);
        }

        // 🔊 Reproducir sonido de disparo
        if (shootSound != null)
        {
            audioSource.pitch = Random.Range(0.95f, 1.05f); // tono aleatorio opcional
            audioSource.PlayOneShot(shootSound, shootVolume);
        }
    }
}
