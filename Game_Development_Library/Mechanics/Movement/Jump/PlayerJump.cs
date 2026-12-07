using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Rigidbody rb;

    [Header("Scripts")]
    [SerializeField] private PlayerAnimatorController playerAnimatorController;
    [SerializeField] private Control control;
    [SerializeField] private PlayerAudio playerAudio;
    [SerializeField] private GroundCheck groundCheck;

    [Header("Properties")]
    [SerializeField] private float force;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        force = 8f;

        if(rb == null)
            rb = GetComponent<Rigidbody>();
    }

    public void jump()
    {
        playerAnimatorController.startJump();
        rb.AddForce(Vector3.up * force, ForceMode.Impulse);
        playerAudio.playJump();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (control.jumpPressed && rb.linearVelocity.y <= 0.1f && groundCheck.isGrounded && !control.crouchPressed)
        {
            jump();
        }
    }
}
