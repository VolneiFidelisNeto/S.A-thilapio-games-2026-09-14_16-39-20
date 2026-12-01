using UnityEngine;
using TMPro;

/// <summary>
/// Fuzil do jogador (2D) com contador de munição.
/// Atira automaticamente enquanto o botão estiver pressionado.
/// Coloque este script no Player (ou num objeto filho dele).
/// </summary>
public class RifleWeapon : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Transform firePoint;          // Ponto de onde sai o tiro (o eixo X/direita aponta para frente)
    [SerializeField] private GameObject bulletPrefab;      // Prefab da bala (precisa de Rigidbody2D)
    [SerializeField] private TextMeshProUGUI ammoText;     // Texto do contador na UI (opcional)
    [SerializeField] private GameObject weaponVisual;      // Sprite do fuzil na mão do player (opcional)
    [SerializeField] private AudioClip shootSound;         // Opcional
    [SerializeField] private AudioClip emptySound;         // Opcional

    [Header("Munição")]
    [SerializeField] private int maxAmmo = 120;
    [SerializeField] private int currentAmmo = 0;

    [Header("Disparo")]
    [SerializeField] private float bulletSpeed = 22f;
    [SerializeField] private float bulletLifetime = 2f;
    [SerializeField] private float fireRate = 0.1f;        // Segundos entre disparos (0.1 = 10 tiros/s)
    [SerializeField] private float spreadAngle = 4f;       // Dispersão total do tiro, em graus
    [SerializeField] private bool automatic = true;        // false = um tiro por clique

    private bool hasRifle;
    private float nextFireTime;

    public bool HasRifle => hasRifle;
    public int CurrentAmmo => currentAmmo;

    private void Start()
    {
        if (weaponVisual != null) weaponVisual.SetActive(hasRifle);
        UpdateAmmoUI();
    }

    private void Update()
    {
        if (!hasRifle) return;

        bool pressed = automatic ? Input.GetButton("Fire1") : Input.GetButtonDown("Fire1");

        if (pressed && Time.time >= nextFireTime)
        {
            TryShoot();
        }
    }

    /// <summary>Chamado pelo item coletável.</summary>
    public void Equip(int ammoAmount)
    {
        hasRifle = true;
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

        float angleOffset = Random.Range(-spreadAngle / 2f, spreadAngle / 2f);
        Quaternion rotation = firePoint.rotation * Quaternion.Euler(0f, 0f, angleOffset);

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, rotation);

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = rotation * Vector3.right * bulletSpeed;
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
            ammoText.text = hasRifle ? $"Munição: {currentAmmo}/{maxAmmo}" : "";
        }
    }
}
