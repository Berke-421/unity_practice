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

            Application.targetFrameRate = 144;
        }

        void LateUpdate()
        {
            if (playerTransform == null) return;

            yaw += control.MouseDirection.x * mouseSensitivity; // Yaw, karakterin etrafında dönmesini sağlar
            pitch -= control.MouseDirection.y * mouseSensitivity; // Pitch, kameranın yukarı ve aşağı hareketini kontrol eder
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

            if (CharacterRotationEnabled) playerTransform.Rotate(Vector3.up * control.MouseDirection.x * mouseSensitivity); // karakterin kendi etrafında dönmesini sağlar
        }
    }
}
