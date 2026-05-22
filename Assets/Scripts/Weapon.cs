using UnityEngine;
using UnityEngine.UI;

public class Weapon : MonoBehaviour
{
    [Header("Atış Ayarları")]
    [SerializeField] public float damage = 25f;
    [SerializeField] private float range = 100f;
    [SerializeField] public float fireRate = 10f;
    [SerializeField] public int magazineSize = 30;
    [SerializeField] private int currentAmmo;
    [SerializeField] private float reloadTime = 2f;
    [SerializeField] private float recoilForce = 2f;

    [Header("Efektler")]
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private GameObject hitEffectPrefab;
    [SerializeField] private AudioSource shotSound;
    [SerializeField] private AudioSource reloadSound;
    [SerializeField] private AudioSource dryFireSound;

    [Header("UI (Opsiyonel)")]
    [SerializeField] private Text ammoText;

    private float nextTimeToFire = 0f;
    private bool isReloading = false;
    private Camera playerCamera;
    private RB_FPSController playerController;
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

        if (ammoText != null)
            ammoText.text = $"{currentAmmo} / {magazineSize}";

        if (Input.GetButton("Fire1") && Time.time >= nextTimeToFire)
        {
            if (currentAmmo > 0)
                Shoot();
            else
                DryFire();
        }

        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < magazineSize && !isReloading)
        {
            StartCoroutine(Reload());
        }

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

        if (muzzleFlash != null)
            muzzleFlash.Play();
        if (shotSound != null)
            shotSound.Play();

        recoilTimer = 0.2f;

        RaycastHit hit;
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, range))
        {
            IDamageable damageable = hit.collider.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(damage);
                Debug.Log("Hasar verildi: " + damage);
            }
            else
            {
                Debug.Log("IDamageable bulunamadı! Obje: " + hit.collider.name);
            }

            // Vuruş efekti (opsiyonel)
            if (hitEffectPrefab != null)
            {
                GameObject effect = Instantiate(hitEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(effect, 1f);
            }
            else
            {
                Debug.Log("Hiçbir şey vurulmadı!");
            }
        }

    }

    void DryFire()
    {
        if (!isReloading && dryFireSound != null)
        {
            dryFireSound.Play();
            StartCoroutine(Reload());
        }
        else if (dryFireSound != null)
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

public interface IDamageable
{
    void TakeDamage(float damage);
}