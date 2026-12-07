using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] public Animator animator;

    [Header("Scripts")]
    [SerializeField] private Control control;
    [SerializeField] private GroundCheck groundCheck;

    private PlayerMovement playerMovement;
    private PlayerJump playerJump;
    private PlayerCrouch playerCrouch;


    [Header("Properties")]
    private bool isWalking;
    private bool wasInAir;
    private float idleTimeOut;

    void Awake()
    {
        if(animator == null)
            animator = GetComponent<Animator>();

        if (animator == null)
            Debug.LogError("Rigidbody component reference is missing!");

        animator.SetBool("jump", false);

        isWalking = false;
        idleTimeOut = 0f;

        playerMovement = GetComponent<PlayerMovement>();
        playerJump = GetComponent<PlayerJump>();
        playerCrouch = GetComponent<PlayerCrouch>();
    }

    // ----------------------------- Jump Animation -----------------------------
    public void startJump() => animator.SetBool("jump", true);

    private void SetJumpState()
    {
        if (playerJump == null) return;

        if (!groundCheck.isGrounded) // havadaysa yani yere temas etmiyorsa
        {
            animator.SetBool("fall", true);  // havadayken havada kalma animasyonu tetiklenir

            wasInAir = true;
        }

        else // yerdeyse yani yere temas ediyorsa
        {
            animator.SetBool("fall", false);

            if (!animator.GetBool("fall")) animator.SetTrigger("fallEx"); // eğer takılma olursa havada kalma animasyonuna müdahele edilir

            // Sadece havadan yeni indiysek
            if (wasInAir)
            {
                animator.SetTrigger(control.directionY == 1 || control.directionX == 1 ? "landMove" : "landIdle");

                animator.SetBool("jump", false); // zıplama animasyonu durdurulur
                wasInAir = false;
            }
        }
    }

    // ----------------------------- Walk Animation -----------------------------
    private void SetWalkingState()
    {
        if (playerMovement == null) return;

        animator.SetBool("walk", control.directionY != 0 || control.directionX != 0);
    }

    // ----------------------------- Crouch Animation -----------------------------

    private void SetCrouchState()
    {
        if (playerCrouch == null) return;

        animator.SetBool("crouch", control.crouchPressed);

        if (control.crouchPressed)
        {
            animator.SetBool("crouchIdle", true);

            animator.SetBool("crouchMove", control.directionY != 0 || control.directionX != 0);
        }

        else
        {
            animator.SetBool("crouchMove", false);

            animator.SetBool("crouchIdle", false);
        }
    }

    void Update()
    {
        // move animation
        SetWalkingState();

        // jump animation
        SetJumpState();

        // crouch animation
        SetCrouchState();
    }
}
