using UnityEngine;
using TMPro;

/// <summary>
/// Shotgun do jogador (2D) com contador de munição.
/// Coloque este script no Player (ou num objeto filho dele).
/// </summary>
public class ShotgunWeapon : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Transform firePoint;          // Ponto de onde saem os tiros (o eixo X/direita aponta para frente)
    [SerializeField] private GameObject pelletPrefab;      // Prefab do projétil (precisa de Rigidbody2D)
    [SerializeField] private TextMeshProUGUI ammoText;     // Texto do contador na UI (opcional)
    [SerializeField] private GameObject weaponVisual;      // Sprite da shotgun na mão do player (opcional)

    [Header("Munição")]
    [SerializeField] private int maxAmmo = 30;
    [SerializeField] private int currentAmmo = 0;

    [Header("Disparo")]
    [SerializeField] private int pelletsPerShot = 6;
    [SerializeField] private float spreadAngle = 25f;      // Abertura total do cone, em graus
    [SerializeField] private float pelletSpeed = 14f;
    [SerializeField] private float pelletLifetime = 1.2f;
    [SerializeField] private float fireRate = 0.8f;        // Segundos entre disparos

    private bool hasShotgun;
    private float nextFireTime;

    public bool HasShotgun => hasShotgun;
    public int CurrentAmmo => currentAmmo;

    private void Start()
    {
        if (weaponVisual != null) weaponVisual.SetActive(hasShotgun);
        UpdateAmmoUI();
    }

    private void Update()
    {
        if (!hasShotgun) return;

        if (Input.GetButtonDown("Fire1") && Time.time >= nextFireTime)
        {
            TryShoot();
        }
    }

    /// <summary>Chamado pelo item coletável.</summary>
    public void Equip(int ammoAmount)
    {
        hasShotgun = true;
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
        if (currentAmmo <= 0)
        {
            // Aqui você pode tocar um som de "sem munição"
            return;
        }

        nextFireTime = Time.time + fireRate;
        currentAmmo--;

        for (int i = 0; i < pelletsPerShot; i++)
        {
            float angleOffset = Random.Range(-spreadAngle / 2f, spreadAngle / 2f);
            Quaternion rotation = firePoint.rotation * Quaternion.Euler(0f, 0f, angleOffset);

            GameObject pellet = Instantiate(pelletPrefab, firePoint.position, rotation);

            Rigidbody2D rb = pellet.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = rotation * Vector3.right * pelletSpeed;
                // Unity 2022 ou anterior: use rb.velocity em vez de rb.linearVelocity
            }

            Destroy(pellet, pelletLifetime);
        }

        UpdateAmmoUI();
    }

    private void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            ammoText.text = hasShotgun ? $"Munição: {currentAmmo}/{maxAmmo}" : "";
        }
    }
}
