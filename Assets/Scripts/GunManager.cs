using UnityEngine;
using System.Collections;
using TMPro;

public class GunManager : MonoBehaviour
{
    [Header("References")]
    public GameObject gunObject;
    public Animator animator;
    public Transform firePoint;
    public Camera playerCamera;
    public ParticleSystem muzzleFlash;
    public ParticleSystem bloodEffect;
    public AudioSource soundAudioSource;
    public AudioClip shootingSoundClip;
    public AudioClip reloadSoundClip;

    [Header("Aiming")]
    public float normalFOV = 60f;
    public float aimFOV = 40f;
    public float aimSpeed = 10f;

    [Header("Gun Settings")]
    public bool isAuto = false;
    public float fireRate = 0.1f;
    public float fireRange = 50f;
    public int damagePerShoot = 10;
    public int damagePerShootHeadshot = 100;
    public int maxAmmo = 30;
    private int currentAmmo;

    private float nextFireTime = 0f;
    public Light muzzleLight;

    [Header("UI")]
    public TextMeshProUGUI ammoText;


    void Start(){
        if (playerCamera == null){
            playerCamera = Camera.main;
            Debug.LogWarning("playerCamera was not assigned in Inspector, defaulting to Camera.main");
        }

        if (playerCamera == null){
            Debug.LogError("playerCamera is still null after fallback!");
        }
        
        currentAmmo = maxAmmo;

        UpdateAmmoUI();
    }

    void Update()
    {
        // ---Aiming---
        bool isAiming = Input.GetButton("Fire2");
        animator.SetBool("Aim", isAiming);

        float targetFOV = isAiming ? aimFOV : normalFOV;
        playerCamera.fieldOfView = Mathf.Lerp(
            playerCamera.fieldOfView,
            targetFOV,
            Time.deltaTime * aimSpeed
        );

        // ---Shooting---
        bool isShooting = isAuto ? Input.GetButton("Fire1") : Input.GetButtonDown("Fire1");
        animator.SetBool("Shoot", isShooting);

        if (isShooting && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
{
    if (currentAmmo <= 0)
    {
        Debug.Log("Out of ammo!");
        return;
    }

    Debug.Log("Shoot() function called");

    RaycastHit hit;
    if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, fireRange))
    {
        Debug.Log("Hit: " + hit.transform.name);

        ZombieAI zombieAI = hit.collider.GetComponent<ZombieAI>();
        if (zombieAI != null)
        {
            zombieAI.TakeDamage(damagePerShoot);
            if (bloodEffect != null)
            {
                ParticleSystem blood = Instantiate(bloodEffect, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(blood.gameObject, blood.main.duration);
            }
        }

        //Stage 1
        ZombieHealth zombieHealth = hit.collider.GetComponent<ZombieHealth>();
        if (zombieHealth != null)
        {
            zombieHealth.TakeDamage(damagePerShootHeadshot);
            if (bloodEffect != null)
            {
                ParticleSystem blood = Instantiate(bloodEffect, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(blood.gameObject, blood.main.duration);
            }
        }

    }

    // Play Muzzle Flash
    if (muzzleFlash != null)
        muzzleFlash.Play();

    // Flash the muzzle light briefly
    if (muzzleLight != null)
    {
        muzzleLight.enabled = false;
        StartCoroutine(DisableMuzzleLight());
    }

    // Play Sound
    if (soundAudioSource != null && shootingSoundClip != null)
        soundAudioSource.PlayOneShot(shootingSoundClip);

    currentAmmo--;
    UpdateAmmoUI();
}

    private IEnumerator DisableMuzzleLight()
    {
        yield return new WaitForSeconds(0.1f);
        if (muzzleLight != null)
            muzzleLight.enabled = false;
    }
    public void AddAmmo(int amount){
        currentAmmo = Mathf.Min(currentAmmo + amount, maxAmmo);
        Debug.Log("Ammo picked up: " + amount + " | Current Ammo: " + currentAmmo);

        if (soundAudioSource != null && reloadSoundClip != null){
            soundAudioSource.PlayOneShot(reloadSoundClip);
        }

        UpdateAmmoUI();
    }

    void UpdateAmmoUI(){
        if (ammoText != null)
        {
            ammoText.text = $"Ammo: {currentAmmo} / {maxAmmo}";
        }
    }


}
