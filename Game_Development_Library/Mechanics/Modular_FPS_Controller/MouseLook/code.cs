using UnityEngine;

namespace BerkeAdam.ModularFirstPersonController
{
    public class FPSMouseLook : MonoBehaviour
    {
        private Controller controller;
        [SerializeField] private Transform playerTransform;

        public float sensitivity = 0.1f;
        private float xRotation;

        void Awake()
        {
            transform.SetParent(playerTransform);

            controller = GetComponentInParent<Controller>(); 

            if (controller == null)
                Debug.LogError("Controller script is missing from the parent object");

            if (playerTransform == null)
                Debug.LogError("Player Transform is missing from the CameraSettings script");
        }

        void Start()
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }

        void Update()
        {
            if (controller == null || playerTransform == null)
                return;

            float mouseX = controller.lookInput.x * sensitivity;
            float mouseY = controller.lookInput.y * sensitivity;

            xRotation -= mouseY; // x yukarı için negatif değer alır ama mouseY pozitif değer alır dengelemek için çıkartıyoruz
            xRotation = Mathf.Clamp(xRotation, -90f, 90f); // kamera yukarı aşağı bakma açısını sınırlar
            transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f); // sadece kamera üste alta bakacak

            transform.parent.Rotate(Vector3.up * mouseX); // karakter transformunu sağa sola döndürür bu sayede kamera da döner
        }
    }
}
