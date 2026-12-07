using Unity.VisualScripting;
using UnityEngine;

public class PlayerCrouch : MonoBehaviour
{
    [Header("Script References")]
    [SerializeField] private Control control;
    [SerializeField] private PlayerAnimatorController playerAnimatorController;

    [Header("Components")]
    [SerializeField] private CapsuleCollider capsuleCollider;
    [SerializeField] private Rigidbody rb;

    [Header("Properties")]
    [SerializeField] private float crouchHeight;
    [SerializeField] private float standingHeight;
    [SerializeField] private Vector3 crouchCenter;
    [SerializeField] private Vector3 standingCenter;
    private bool wasCrouching;

    void Awake()
    {
        if (control == null) control = GetComponent<Control>();
        if (playerAnimatorController == null) playerAnimatorController = GetComponent<PlayerAnimatorController>();
        if (capsuleCollider == null) capsuleCollider = GetComponent<CapsuleCollider>();
        if (rb == null) rb = GetComponent<Rigidbody>();

        if (control == null) Debug.LogError("Control script reference is missing!");
        if (playerAnimatorController == null) Debug.LogError("PlayerAnimatorController script reference is missing!");
        if (capsuleCollider == null) Debug.LogError("CapsuleCollider component reference is missing!");
        if (rb == null) Debug.LogError("Rigidbody component reference is missing!");

        wasCrouching = false;

        standingHeight = capsuleCollider.height;
        standingCenter = capsuleCollider.center;

        crouchHeight = standingHeight / 2f;
        crouchCenter = new Vector3(standingCenter.x, crouchHeight / 2f, standingCenter.z); // Crouch pozisyonunu ayarlamak için collider'ın merkezini güncelle
    }

    // Fizik ve Girdi kontrolleri için Update kullanılır
    void Update()
    {
        if (control.crouchPressed != wasCrouching)
        {
            wasCrouching = control.crouchPressed; // Crouch durumunu güncelle
            SetCrouch(wasCrouching); // Collider boyutu ve pozisyonunu güncelle
        }
    }

    private void SetCrouch(bool crouch)
    {
        // 1. Collider Boyutu Değiştirme
        capsuleCollider.height = crouch ? crouchHeight: standingHeight;

        // 2. Collider Pozisyonunu Değiştirme
        capsuleCollider.center = crouch ? crouchCenter: standingCenter;
    }
}
