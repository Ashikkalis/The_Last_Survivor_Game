using UnityEngine;

public class GunPickup : MonoBehaviour
{
    public Animator playerAnimator;
    public RuntimeAnimatorController armedAnimator;
    public MonoBehaviour unarmedMovementScript;
    public MonoBehaviour armedMovementScript;

    private bool isPlayerInRange = false;
    private GameObject player;
    public GameObject handGun;
    public GameObject ammoTextObject;

    void Update()
    {
        if (isPlayerInRange){
            if (Input.GetKeyDown(KeyCode.E)){
                Debug.Log("E pressed - trying to pick up gun");
                PickupGun();
            }
        }
    }

    private void PickupGun()
    {
        if (player != null)
        {
            // Switch animator
            playerAnimator.runtimeAnimatorController = armedAnimator;

            // Switch scripts
            unarmedMovementScript.enabled = false;
            armedMovementScript.enabled = true;

            if (handGun != null){
             handGun.SetActive(true);
            }

            ammoTextObject.SetActive(true);

            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            player = other.gameObject;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            player = null;
        }
    }
}
