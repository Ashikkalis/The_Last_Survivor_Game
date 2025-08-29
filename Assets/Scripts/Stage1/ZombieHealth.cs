using UnityEngine;

public class ZombieHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;
    private Animator animator;
    private bool isDead = false;
    public GameObject zombieDeathEffect;
    public GameObject soldierStaffMessage;
    public GameObject doorMessage;

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            doorMessage.SetActive(false);
            soldierStaffMessage.SetActive(true);
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        animator.SetBool("Die", true);
        GetComponent<Collider>().enabled = false; 
        this.enabled = false;
    }
}
