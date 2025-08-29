using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class UnarmedPlayerMovement : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float turnSpeed = 150f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    private Animator animator;
    [Header("Player Health and Damage")]
    private int maxHealth = 100;
    public int currentHealth;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        GroundCheck();
        MoveAndRotate();
        Jump();
        ApplyGravity();
    }

    void GroundCheck()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
    }

    void MoveAndRotate()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        transform.Rotate(Vector3.up * horizontalInput * turnSpeed * Time.deltaTime);

        Vector3 move = transform.forward * verticalInput;
        controller.Move(move * moveSpeed * Time.deltaTime);

        animator.SetFloat("Speed", Mathf.Abs(verticalInput));
    }

    void Jump()
    {
        if (Input.GetButtonDown("Jump")){
            Debug.Log("Spacebar pressed!");

            
            Debug.Log("Grounded. Jumping!");
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            animator.SetTrigger("Jump 0");
        }
    }

    void ApplyGravity()
    {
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

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
        }
    }
}
