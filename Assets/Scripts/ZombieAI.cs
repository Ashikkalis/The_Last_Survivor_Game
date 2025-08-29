using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.AI;
using Unity.VisualScripting;
public class ZombieAI : MonoBehaviour
{
    public NavMeshAgent navAgent;
    public enum ZombieState{
        Idle,
        Chase,
        Attack,
        Dead
    }
    public Animator animator;

    public ZombieState currentState = ZombieState.Idle;
    public Transform player;
    public float detectionRange = 10f;
    public float attackRange = 2f;
    public float attackCooldown = 2f;
    public float attackDelay = 1.5f;
    public int damage = 10;
    public int health = 100;

    private bool isAttacking;
    private float lastAttackingTime;
    private CapsuleCollider capsuleCollider;

    void Start()
    {
        navAgent = GetComponent<NavMeshAgent>();
        capsuleCollider = GetComponent<CapsuleCollider>();
        lastAttackingTime = -attackCooldown;
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        switch (currentState)
        {
            case ZombieState.Idle:
                animator.SetBool("IsWalking", false);
                animator.SetBool("IsAttacking", false);
                if (Vector3.Distance(transform.position, player.position) <= detectionRange){
                    currentState = ZombieState.Chase;
                }
                break;
            case ZombieState.Chase:
                animator.SetBool("IsWalking", true);
                animator.SetBool("IsAttacking", false);
                navAgent.SetDestination(player.position);
                if (Vector3.Distance(transform.position, player.position) <= attackRange){
                    currentState = ZombieState.Attack;
                }
                break;
            case ZombieState.Attack:
                animator.SetBool("IsAttacking", true);
                navAgent.SetDestination(transform.position);

                if (!isAttacking && Time.time - lastAttackingTime >= attackCooldown){
                    StartCoroutine(AttackWithDelay());
                    Debug.Log("Attacking player!");
                }
                
                if (Vector3.Distance(transform.position, player.position) > attackRange){
                    currentState = ZombieState.Chase;
                }
                break;
            case ZombieState.Dead:
                animator.SetBool("IsWalking", false);
                animator.SetBool("IsAttacking", false); 
                animator.SetBool("IsDead", true);
                navAgent.enabled = false;
                capsuleCollider.enabled = false;
                enabled = false;
                Debug.Log("Dead!");
                break;
        }
    }

    private IEnumerator AttackWithDelay()
    {
        isAttacking = true;

        PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.TakeDamage(damage);
            Debug.Log("Player Health: " + playerMovement.currentHealth);
        }
        yield return new WaitForSeconds(attackDelay);
        lastAttackingTime = Time.time;
        isAttacking = false;
        currentState = ZombieState.Chase;
    }

    public void TakeDamage(int damageAmount){
        if (currentState != ZombieState.Dead){
            health -= damageAmount;
            if (health <= 0){
                currentState = ZombieState.Dead;
                Die();
            }
        }
    }

    private void Die(){
        currentState = ZombieState.Dead;
        Debug.Log("Zombie has died!");
    }
}
