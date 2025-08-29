using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class KeyPickup : MonoBehaviour
{
    public GameObject doorToUnlock;
    public TextMeshProUGUI messageText;
    public GameObject antidoteSuccess;
    public float messageDuration = 2f;

    void Start()
    {
        if (messageText != null)
            messageText.gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (doorToUnlock != null)
                doorToUnlock.SetActive(false);

            if (messageText != null)
            {
                antidoteSuccess.SetActive(false);
                messageText.gameObject.SetActive(true);
            }

            Destroy(gameObject);
        }
    }
}
