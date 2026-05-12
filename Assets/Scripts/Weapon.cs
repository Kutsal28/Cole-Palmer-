using UnityEngine;
using UnityEngine.UI;   // Eğer UI text ile mermi gösterecekseniz

public class Weapon : MonoBehaviour
{
    [Header("Atış Ayarları")]
    [SerializeField] private float damage = 25f;
    [SerializeField] private float range = 100f;
    [SerializeField] private float fireRate = 10f;      // Atış hızı (atış/saniye)
    [SerializeField] private int magazineSize = 30;
    [SerializeField] private int currentAmmo;
    [SerializeField] private float reloadTime = 2f;
    [SerializeField] private float recoilForce = 2f;    // Kameraya geri tepme

    [Header("Efektler")]
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private GameObject hitEffectPrefab; // Vuruş efekti (opsiyonel)
    [SerializeField] private AudioSource shotSound;
    [SerializeField] private AudioSource reloadSound;
    [SerializeField] private AudioSource dryFireSound;    // Boş atış sesi

    [Header("UI (Opsiyonel)")]
    [SerializeField] private Text ammoText;

    // Gizli değişkenler
    private float nextTimeToFire = 0f;
    private bool isReloading = false;
    private Camera playerCamera;
    private RB_FPSController playerController; // FPS controller referansı (opsiyonel recoil için)
    private float originalCameraY;
    private float recoilTimer = 0f;

    void Start()
    {
        currentAmmo = magazineSize;
        playerCamera = GetComponentInParent<Camera>();
        if (playerCamera == null)
            playerCamera = Camera.main;

        playerController = GetComponentInParent<RB_FPSController>();
        if (playerController != null)
            originalCameraY = playerCamera.transform.localPosition.y;
    }

    void Update()
    {
        if (isReloading) return;

        // Mermi kontrolü (UI)
        if (ammoText != null)
            ammoText.text = $"{currentAmmo} / {magazineSize}";

        // Ateş etme (sola tık)
        if (Input.GetButton("Fire1") && Time.time >= nextTimeToFire)
        {
            if (currentAmmo > 0)
                Shoot();
            else
                DryFire();
        }

        // Reload (R tuşu)
        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < magazineSize && !isReloading)
        {
            StartCoroutine(Reload());
        }

        // Geri tepme efekti (kamerayı yavaşça eski haline döndür)
        if (recoilTimer > 0)
        {
            recoilTimer -= Time.deltaTime;
            float targetY = originalCameraY - recoilForce * 0.05f;
            playerCamera.transform.localPosition = new Vector3(0, Mathf.Lerp(playerCamera.transform.localPosition.y, targetY, Time.deltaTime * 10f), 0);
        }
        else
        {
            playerCamera.transform.localPosition = Vector3.Lerp(playerCamera.transform.localPosition, new Vector3(0, originalCameraY, 0), Time.deltaTime * 8f);
        }
    }

    void Shoot()
    {
        nextTimeToFire = Time.time + 1f / fireRate;
        currentAmmo--;

        // Efektler
        if (muzzleFlash != null)
            muzzleFlash.Play();
        if (shotSound != null)
            shotSound.Play();

        // Kamera geri tepmesi
        recoilTimer = 0.2f;
        // Ayrıca mouse look'un Y eksenine küçük bir sapma ekleyebilirsiniz (custom recoil) – opsiyonel.

        // Raycast ile hedefe vuruş
        RaycastHit hit;
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, range))
        {
            // Hedefe hasar verme (eğer hedefte IDamageable varsa)
            IDamageable damageable = hit.collider.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(damage);
            }

            // Vuruş efekti (opsiyonel)
            if (hitEffectPrefab != null)
            {
                GameObject effect = Instantiate(hitEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(effect, 1f);
            }
        }

        // Hasar alma arayüzü (isteğe bağlı)
    }

    void DryFire()
    {
        if (dryFireSound != null)
            dryFireSound.Play();
    }

    System.Collections.IEnumerator Reload()
    {
        isReloading = true;
        if (reloadSound != null)
            reloadSound.Play();

        yield return new WaitForSeconds(reloadTime);

        currentAmmo = magazineSize;
        isReloading = false;
    }
}

// Hasar alabilen nesneler için interface (düşmanlara ekleyin)
public interface IDamageable
{
    void TakeDamage(float damage);
}