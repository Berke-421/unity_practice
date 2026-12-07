using BerkeAdam.ModularController;
using UnityEngine;

namespace BerkeAdam.ModularController
{
    public class ThirdPersonCameraController : MonoBehaviour
    {
        [SerializeField] private float distance = 2.5f;
        [SerializeField] private float height = 1.5f;
        [SerializeField] private float mouseSensitivity = 0.5f;
        [SerializeField] private float minPitch = -30f;
        [SerializeField] private float maxPitch = 60f;

        [SerializeField] private float radius = 0.3f;
        [SerializeField] private float collisionOffset = 0.1f;

        [SerializeField] private LayerMask collisionLayers;
        [SerializeField] private bool CharacterRotationEnabled = false;

        private Transform playerTransform;
        private ThirdPersonController thirdPersonController;

        private float yaw;
        private float pitch;

        void Awake()
        {
            thirdPersonController = FindAnyObjectByType<ThirdPersonController>();
            playerTransform = thirdPersonController.transform;

            yaw = playerTransform.eulerAngles.y; // Yaw, karakterin etrafında dönmesini sağlar

            collisionLayers = LayerMask.GetMask("Default", "Ground");

            Cursor.lockState = CursorLockMode.Locked;

            Application.targetFrameRate = 144;
        }

        void LateUpdate()
        {
            if (playerTransform == null) return;

            yaw += thirdPersonController.MouseDirection.x * mouseSensitivity; // thirdPersonController.MouseDirection.x değerini her frame yaw'a ekleyerek güncelleyip karakterin etrafında dönmesini sağlar
            pitch -= thirdPersonController.MouseDirection.y * mouseSensitivity; // thirdPersonController.MouseDirection.y değerini her frame pitch'e ekleyerek kameranın yukarı ve aşağı hareketini sağlar
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch); // Pitch, kameranın yukarı ve aşağı hareketini sınırlamak için kullanılır

            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
            Vector3 targetPosition = playerTransform.position + Vector3.up * height;
            Vector3 desiredDirection = rotation * Vector3.back; // bu değişkenin tuttuğu yön karakterin tam arkasına bakacak şekilde ayarlar

            // --- COLLISION KONTROLÜ ---
            float finalDistance = distance; // ideal mesafe, çarpışma kontrolü yapılmadan önceki mesafedir
            RaycastHit hit;

            if (Physics.SphereCast(targetPosition, radius, desiredDirection, out hit, distance, collisionLayers)) // çarpışma var mı diye kontrol edilir
            {
                finalDistance = hit.distance - collisionOffset; // çarpışmanın mesafes, artık ideal çarpışma olur.
            }

            finalDistance = Mathf.Clamp(finalDistance, 0.01f, distance); // duvara gelen mesafe ne 0.5'ten az olacak ne de distance'dan fazla olacak

            // arkaya bakan yönü mesafe ile çarptırarak kameranın pozisyonunu ayarlar ve bunu karakter pozisyonuna ekleyerek nereden başlayacağını belirler
            transform.position = targetPosition + desiredDirection * finalDistance; 
            
            // --- COLLISION KONTROLÜ SONU ---
            transform.LookAt(targetPosition); // kamera karaktere bakacak şekilde ayarlanır

            if (CharacterRotationEnabled) playerTransform.Rotate(Vector3.up * thirdPersonController.MouseDirection.x * mouseSensitivity); // karakterin kendi etrafında dönmesini sağlar
        }
    }
}
