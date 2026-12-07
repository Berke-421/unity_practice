using BerkeAdam.ModularController;
using UnityEngine;


namespace BerkeAdam.ModularController
{
    public class ThirdPersonController : MonoBehaviour
    {
        [HideInInspector] public Rigidbody rb;
        [HideInInspector] public CapsuleCollider capsuleCollider;

        protected PlayerAudio playerAudio;
        protected PlayerJump playerJump;
        protected PlayerCrouch playerCrouch;

        public LayerMask GroundLayer; // default to all layers

        [SerializeField] private ModulerController_Input inputAction;
        [HideInInspector] public float directionY;
        [HideInInspector] public float directionX;
        [HideInInspector] public bool jumpPressed;
        [HideInInspector] public bool crouchPressed;
        public Vector2 MouseDirection { get; private set; }

        [Header("Ground Check")]
        private float sphereRadius; // stores the collider's radius
        private float groundCheckOffset = 0.12f; // small offset to more accurately check character's contact with the ground
        private Vector3 spherePosition; // sphere's world-space position
        [HideInInspector] public bool isGrounded;

        private Camera playerCamera;
        private Vector3 move;
        [Header("Movement Settings")]
        [SerializeField] private float speed = 3f;
        [SerializeField] private float RotationSpeed = 12f;
        [SerializeField] private float slopeCheckDistanceMultiplier = 1f; // reference: how far down to check relative to normal height
        [SerializeField] private float slopeCheckRadiusMultiplier = 0.3f; // reference: relative to the capsule's radius
        private Vector3 slopeNormal = Vector3.up;

        [HideInInspector] public Animator animator;
        private bool wasInAir;
        private AnimatorStateInfo AnimatorStateInfo;

        void Awake()
        {
            // Get references to the Rigidbody and CapsuleCollider components
            rb = GetComponent<Rigidbody>();
            capsuleCollider = GetComponent<CapsuleCollider>();

            // moduler controller components
            playerAudio = GetComponent<PlayerAudio>();
            playerJump = GetComponent<PlayerJump>();
            playerCrouch = GetComponent<PlayerCrouch>();

            // Initialize the input action and enable the player act
            inputAction = new ModulerController_Input();
            inputAction.Player.Enable();
            jumpPressed = crouchPressed = false;

            rb.freezeRotation = true; // prevent the Rigidbody from rotating due to physics interactions

            // Initialize the ground check variables
            isGrounded = true;

            // we reference the capsule's radius so the sphere is near it
            // and sensibly represents the character's foot width
            sphereRadius = capsuleCollider.radius * 0.9f; // reduce the radius slightly so the character's feet contact the ground properly

            // Movement and rotation settings
            playerCamera = Camera.main;
            RotationSpeed = 12f;
            speed = 3f;

            animator = GetComponent<Animator>();
            animator.SetBool("jump", false);
            animator.SetBool("fall", false);
            AnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);

            if (playerCamera == null)
                Debug.LogError("Main Camera is missing from the PlayerMovement script");
                
            if (capsuleCollider == null)
                Debug.LogError("CapsuleCollider component is missing from the ThirdPersonController script");
        }

        public void ReadInput() // update
        {
            if (inputAction == null)
                inputAction = new ModulerController_Input();

            directionY = inputAction.Player.Move.ReadValue<Vector2>().y; // W S - up down arrow
            directionX = inputAction.Player.Move.ReadValue<Vector2>().x; // A D - left right arrow

            jumpPressed = inputAction.Player.Jump.WasPressedThisFrame(); // Space

            if (inputAction.Player.Crouch.WasPressedThisFrame() && directionY == 0 && directionX == 0) // directionY/X == 0, so if crouch is pressed while walking, the character will crouch when it stops
            {
                crouchPressed = !crouchPressed;
            }

            MouseDirection = inputAction.Player.Look.ReadValue<Vector2>(); // Mouse movement

            // Debug.Log($"MouseDirection: {MouseDirection}");
        }

        public void GroundCheck() // fixed update
        {
            if (capsuleCollider == null)
            {
                return;
            }

            // we calculate the position of the sphere based on the bottom of the capsule collider
            float bottomY = capsuleCollider.bounds.min.y;

            spherePosition = new Vector3(
                capsuleCollider.bounds.center.x,
                bottomY + sphereRadius - groundCheckOffset,
                capsuleCollider.bounds.center.z
            );

            isGrounded = Physics.CheckSphere(spherePosition, sphereRadius, GroundLayer);
        }

        public void Movement() // fixed update
        {
            if (playerCamera == null || rb == null)
                return;

            // Get the camera's forward and right directions but zero the Y axis (ignore looking up/down)
            Vector3 camForward = playerCamera.transform.forward;
            Vector3 camRight = playerCamera.transform.right;

            camForward.y = 0f;
            camRight.y = 0f;

            camForward.Normalize();
            camRight.Normalize();

            // Convert input into world direction relative to the camera
            Vector3 direction = camForward * directionY + camRight * directionX;


            // To change the character's facing direction:
            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction); // "Create a rotation that looks in this vector's direction."

                transform.rotation = Quaternion.Lerp( // Smoothly transition between the current rotation and the target rotation.

                    transform.rotation,
                    targetRotation,
                    RotationSpeed * Time.fixedDeltaTime
                );
            }

            float slopeCheckRadius = capsuleCollider.bounds.extents.x * slopeCheckRadiusMultiplier;
            float slopeCheckDistance = capsuleCollider.bounds.extents.y * slopeCheckDistanceMultiplier;

            // Find the normal of the surface under the foot (no isGrounded check, direct SphereCast result).
            bool onSurface = Physics.SphereCast(
                rb.position + Vector3.up * 0.1f,
                slopeCheckRadius,
                Vector3.down,
                out RaycastHit hit,
                slopeCheckDistance,
                GroundLayer,
                QueryTriggerInteraction.Ignore
            );

            slopeNormal = onSurface ? hit.normal : Vector3.up; // take the ground normal, otherwise point up.

            // Project movement according to the surface normal: when going up/down slopes
            // the character slides following the surface without detaching — preventing jump/bounce.
            // We find the direction parallel to the surface by projecting onto the plane.
            // This adjusts the character movement according to the slope for more natural motion.
            Vector3 slopeAlignedDirection = Vector3.ProjectOnPlane(direction, slopeNormal).normalized;

            move = slopeAlignedDirection * speed * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + move);

            // sound:

            if (playerAudio == null)
                return;

            if (isGrounded && (directionY != 0 || directionX != 0))
                playerAudio.PlayFootstep();
            else
                playerAudio.StopFootstep();
        }

        public void startJump() => animator.SetBool("jump", true);

        private void SetJumpState() // update
        {

            if (!isGrounded) // if in the air (i.e., not touching the ground)
            {
                animator.SetBool("fall", true);  // trigger the falling animation while in air

                wasInAir = true;
            }

            else // else (if on the ground i.e., touching the ground)
            {
                animator.SetBool("fall", false);

                if (!animator.GetBool("fall")) animator.SetTrigger("fallEx"); // if there's a hitch/glitch, reset the falling animation

                if (AnimatorStateInfo.IsName("jump") && AnimatorStateInfo.normalizedTime <= 1f)
                {
                    animator.SetTrigger(directionY != 0 || directionX != 0 ? "landMove" : "landIdle");

                    animator.SetBool("jump", false); // stop the jump animation
                    wasInAir = false;
                }

                // Only if we've just landed from the air
                else if (wasInAir)
                {
                    animator.SetTrigger(directionY != 0 || directionX != 0 ? "landMove" : "landIdle");

                    animator.SetBool("jump", false); // stop the jump animation
                    wasInAir = false;
                }
            }
        }

        // ----------------------------- Walk Animation -----------------------------
        private void SetWalkingState() // update
        {
            animator.SetBool("walk", directionY != 0 || directionX != 0);
        }

        // ----------------------------- Crouch Animation -----------------------------

        private void SetCrouchState() // update
        {
            if (playerCrouch == null) return;

            animator.SetBool("crouch", crouchPressed); // becomes true when pressed and initiates the crouch transition

            if (crouchPressed)  // when the crouch button is pressed
            {
                animator.SetBool("crouchIdle", true); // play idle crouch animation

                animator.SetBool("crouchMove", directionY != 0 || directionX != 0); // play crouch walking animation when moving

                if (animator.GetBool("fall"))
                    crouchPressed = false; // if falling, cancel crouchPressed to prevent crouching while in air
            }

            else // eğilme tuşuna basılmadığında
            {
                if (playerCrouch.ceilingCheck && !crouchPressed) // if there's a ceiling above and crouch isn't pressed
                {
                    animator.SetBool("crouchIdle", true); // play idle crouch animation
                    animator.SetBool("crouchMove", directionY != 0 || directionX != 0); // play crouch walking animation when moving
                    crouchPressed = true; // behave as if the crouch button was pressed
                }

                else
                {
                    animator.SetBool("crouchMove", false); // stop the crouch walking animation when not moving

                    animator.SetBool("crouchIdle", false); // stop the crouch idle animation
                }
            }
        }

        private void Update()
        {
            ReadInput();

            if (animator == null)
            {
                Debug.LogWarning("Animator component reference is missing in ThirdPersonController.cs");
                return;
            }

            SetJumpState();
            SetWalkingState();
            SetCrouchState();
        }

        private void FixedUpdate()
        {
            if (rb == null || capsuleCollider == null)
                return;

            GroundCheck();
            Movement();
        }
    }
}
