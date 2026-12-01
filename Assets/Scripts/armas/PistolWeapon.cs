using UnityEngine;
using TMPro;

/// <summary>
/// Pistola do jogador (2D) com contador de munição.
/// Coloque este script no Player (ou num objeto filho dele).
/// </summary>
public class PistolWeapon : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Transform firePoint;          // Ponto de onde sai o tiro (o eixo X/direita aponta para frente)
    [SerializeField] private GameObject bulletPrefab;      // Prefab da bala (precisa de Rigidbody2D)
    [SerializeField] private TextMeshProUGUI ammoText;     // Texto do contador na UI (opcional)
    [SerializeField] private GameObject weaponVisual;      // Sprite da pistola na mão do player (opcional)
    [SerializeField] private AudioClip shootSound;         // Opcional
    [SerializeField] private AudioClip emptySound;         // Opcional

    [Header("Munição")]
    [SerializeField] private int maxAmmo = 60;
    [SerializeField] private int currentAmmo = 0;

    [Header("Disparo")]
    [SerializeField] private float bulletSpeed = 18f;
    [SerializeField] private float bulletLifetime = 2f;
    [SerializeField] private float fireRate = 0.25f;       // Segundos entre disparos
    [SerializeField] private bool automatic = false;       // true = segurar o botão continua atirando

    private bool hasPistol;
    private float nextFireTime;

    public bool HasPistol => hasPistol;
    public int CurrentAmmo => currentAmmo;

    private void Start()
    {
        if (weaponVisual != null) weaponVisual.SetActive(hasPistol);
        UpdateAmmoUI();
    }

    private void Update()
    {
        if (!hasPistol) return;

        bool pressed = automatic ? Input.GetButton("Fire1") : Input.GetButtonDown("Fire1");

        if (pressed && Time.time >= nextFireTime)
        {
            TryShoot();
        }
    }

    /// <summary>Chamado pelo item coletável.</summary>
    public void Equip(int ammoAmount)
    {
        hasPistol = true;
        if (weaponVisual != null) weaponVisual.SetActive(true);
        AddAmmo(ammoAmount);
    }

    public void AddAmmo(int amount)
    {
        currentAmmo = Mathf.Clamp(currentAmmo + amount, 0, maxAmmo);
        UpdateAmmoUI();
    }

    private void TryShoot()
    {
        nextFireTime = Time.time + fireRate;

        if (currentAmmo <= 0)
        {
            if (emptySound != null)
                AudioSource.PlayClipAtPoint(emptySound, firePoint.position);
            return;
        }

        currentAmmo--;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = firePoint.right * bulletSpeed;
            // Unity 2022 ou anterior: use rb.velocity em vez de rb.linearVelocity
        }

        Destroy(bullet, bulletLifetime);

        if (shootSound != null)
            AudioSource.PlayClipAtPoint(shootSound, firePoint.position);

        UpdateAmmoUI();
    }

    private void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            ammoText.text = hasPistol ? $"Munição: {currentAmmo}/{maxAmmo}" : "";
        }
    }
}
