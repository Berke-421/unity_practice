# Plan
```
using BerkeAdam.ModularController;
using UnityEngine;

namespace BerkeAdam.ModularController
{
    public class ThirdPersonCameraController : MonoBehaviour
    {
        [SerializeField] private float distance = 4f;
        [SerializeField] private float height = 2f;
        [SerializeField] private float mouseSensitivity = 2f;
        [SerializeField] private float minPitch = -30f;
        [SerializeField] private float maxPitch = 60f;

        [SerializeField] private float radius = 0.3f;
        [SerializeField] private float collisionOffset = 0.1f;

        [SerializeField] private LayerMask collisionLayers;
        [SerializeField] private bool CharacterRotationEnabled = true;

        private Transform playerTransform;
        private Control control;

        private float yaw;
        private float pitch;

        void Awake()
        {
            control = FindAnyObjectByType<Control>();
            playerTransform = control.transform;

            yaw = playerTransform.eulerAngles.y;

            // "Player" katmanını collision'dan çıkardım — kamera kendi karakterine çarpıp içeri sıkışmasın
            collisionLayers = LayerMask.GetMask("Default", "Ground");

            Cursor.lockState = CursorLockMode.Locked;

            Application.targetFrameRate = 120;
        }

        void LateUpdate()
        {
            if (playerTransform == null) return;

            yaw += control.MouseDirection.x * mouseSensitivity;
            pitch -= control.MouseDirection.y * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
            Vector3 targetPosition = playerTransform.position + Vector3.up * height;
            Vector3 desiredDirection = rotation * Vector3.back; // Kamera, karakterin arkasına bakacak şekilde yönlendirilir

            // --- COLLISION KONTROLÜ ---
            float finalDistance = distance;
            RaycastHit hit;

            if (Physics.SphereCast(targetPosition, radius, desiredDirection, out hit, distance, collisionLayers))
            {
                finalDistance = hit.distance - collisionOffset;
            }

            finalDistance = Mathf.Clamp(finalDistance, 0.1f, distance);
            transform.position = targetPosition + desiredDirection * finalDistance;

            // --- COLLISION KONTROLÜ SONU ---
            transform.LookAt(targetPosition);

            if (CharacterRotationEnabled) playerTransform.Rotate(Vector3.up * control.MouseDirection.x * mouseSensitivity);
        }
    }
}
```
