using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;


[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour{
    public float moveSpeed = 5f;

    private CharacterController controller;
    public Animator animator;
    private Vector3 inputDir;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    private bool isGrounded;
    private Vector3 velocity;
    public float gravity = -9.81f;

    [Header("Player Health and Damage")]
    private int maxHealth = 100;
    public int currentHealth;
    private bool isDead = false;


    void Start(){
        currentHealth = maxHealth;
        controller = GetComponent<CharacterController>();
    }

    void Update(){
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 inputDir = new Vector3(x, 0, z).normalized;
        float inputMagnitude = inputDir.magnitude;

        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;

        camForward.y = 0;
        camRight.y = 0;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = camForward * z + camRight * x;

        if (moveDir != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
        }

        controller.Move(moveDir * moveSpeed * Time.deltaTime);

        animator.SetFloat("Speed", inputMagnitude, 0.1f, Time.deltaTime);
        animator.SetFloat("Turn", x, 0.1f, Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

    }

    public void TakeDamage(int damageAmount){
        currentHealth -= damageAmount;
        if (currentHealth <= 0){
            currentHealth = 0;
            Die();
        }
    }

    public void Die(){
        if (isDead) return;
        isDead = true;

        Debug.Log("Player has died!");

        if (animator != null){
            animator.SetBool("IsDead", true);
        }

        this.enabled = false;
        controller.enabled = false;

        StartCoroutine(ShowDeathScreenWithDelay());
    }

    private IEnumerator ShowDeathScreenWithDelay(){
        yield return new WaitForSeconds(3f);
        FindObjectOfType<DeathUIManager>().ShowDeathScreen();
    }
}
