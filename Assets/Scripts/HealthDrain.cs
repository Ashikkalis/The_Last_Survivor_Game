using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class HealthDrain : MonoBehaviour
{
    [Header("References")]
    public UnarmedPlayerMovement unarmedMovement;
    public PlayerMovement armedMovement;
    public Image healthBarFill;
    public GameObject deathScreenUI;
    public Animator fadeAnimator;

    [Header("Drain Settings")]
    public int drainAmount = 10;
    public float drainInterval = 5f;

    private float drainTimer = 0f;
    private bool healthDrainEnabled = true;
    private bool isDead = false;

    void Update()
    {
        if (!healthDrainEnabled || isDead) return;

        drainTimer += Time.deltaTime;

        if (drainTimer >= drainInterval)
        {
            drainTimer = 0f;
            ApplyHealthDrain();
        }
    }

    void ApplyHealthDrain()
    {
        if (unarmedMovement != null && unarmedMovement.enabled)
        {
            unarmedMovement.currentHealth -= drainAmount;
            unarmedMovement.currentHealth = Mathf.Clamp(unarmedMovement.currentHealth, 0, 100);
            UpdateHealthUI(unarmedMovement.currentHealth);

            if (unarmedMovement.currentHealth <= 0)
            {
                StartCoroutine(HandleDeath());
            }
        }
        else if (armedMovement != null && armedMovement.enabled)
        {
            armedMovement.currentHealth -= drainAmount;
            armedMovement.currentHealth = Mathf.Clamp(armedMovement.currentHealth, 0, 100);
            UpdateHealthUI(armedMovement.currentHealth);

            if (armedMovement.currentHealth <= 0)
            {
                StartCoroutine(HandleDeath());
            }
        }
    }

    void UpdateHealthUI(float currentHealth)
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = currentHealth / 100f;
        }
    }

    IEnumerator HandleDeath()
    {
        isDead = true;
        healthDrainEnabled = false;

        if (unarmedMovement != null && unarmedMovement.enabled)
        {
            unarmedMovement.Die();
        }
        else if (armedMovement != null && armedMovement.enabled)
        {
            armedMovement.Die();
        }

        yield return new WaitForSeconds(2f);

        if (fadeAnimator != null)
        {
            fadeAnimator.SetTrigger("FadeOut");
        }

        yield return new WaitForSeconds(1.5f);

        if (deathScreenUI != null)
        {
            deathScreenUI.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
