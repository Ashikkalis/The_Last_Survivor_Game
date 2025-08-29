using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    public int ammoAmount = 30;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GunManager gunManager = other.GetComponentInChildren<GunManager>();
            if (gunManager != null)
            {
                gunManager.AddAmmo(ammoAmount);
                Destroy(gameObject);
            }
        }
    }
}
