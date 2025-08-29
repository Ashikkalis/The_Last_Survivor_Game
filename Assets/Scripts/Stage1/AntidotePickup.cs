using System.Collections;
using UnityEngine;

public class AntidotePickup : MonoBehaviour
{
    public GameObject antidoteMessageHide;
    public GameObject antidoteMessageSuccess;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Stop health drain
            HealthDrain healthDrain = other.GetComponent<HealthDrain>();
            if (healthDrain != null)
            {
                healthDrain.enabled = false;
            }

            UnarmedPlayerMovement unarmedMovement = other.GetComponent<UnarmedPlayerMovement>();
            PlayerMovement armedMovement = other.GetComponent<PlayerMovement>();

            if (unarmedMovement != null && unarmedMovement.enabled)
            {
                unarmedMovement.currentHealth = 100;
            }
            else if (armedMovement != null && armedMovement.enabled)
            {
                armedMovement.currentHealth = 100;
            }

            PlayerHealthUI healthUI = FindObjectOfType<PlayerHealthUI>();
            if (healthUI != null && healthUI.healthBarFill != null)
            {
                healthUI.healthBarFill.fillAmount = 1f;
            }

            if (antidoteMessageHide != null)
            {
                antidoteMessageHide.SetActive(false);
                antidoteMessageSuccess.SetActive(true);
                
            }
            Destroy(gameObject);
        }
    }
}
