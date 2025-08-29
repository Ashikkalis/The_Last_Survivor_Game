using UnityEngine;
using System.Collections;

public class SoldierStaffPickup : MonoBehaviour
{
    private bool isPlayerInRange = false;
    public Animator soldierAnimator;
    public GameObject soldierStaffMessage;

    [Header("Win Screen")]
    public WinScreenManager winManager;

    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("E pressed - trying to pick up staff");
            soldierStaffMessage.SetActive(false);
            PickupStaff();
        }
    }

    private void PickupStaff()
    {
        if (soldierAnimator != null)
        {
            soldierAnimator.SetBool("Collect", true);
            Debug.Log("Collect animation triggered!");
            StartCoroutine(TriggerWinScreenAfterDelay(2f));
        }
        else
        {
            Debug.LogWarning("Soldier Animator not assigned!");
        }
    }

    private IEnumerator TriggerWinScreenAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        winManager.ShowWinScreen();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
        }
    }
}
