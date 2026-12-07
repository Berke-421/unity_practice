using BerkeAdam.ModularFirstPersonController;
using UnityEngine;
namespace BerkeAdam.ModularFirstPersonController
{
    public class HeadBobbing : MonoBehaviour
    {
        private Controller controller;

        private Vector3 originalPosition;
        private float timer;

        [SerializeField] public float bobSpeed = 8f;
        [SerializeField] public float bobAmount = 0.02f;

        private void Awake()
        {
            controller = GetComponentInParent<Controller>();
            originalPosition = transform.localPosition;
        }

        private void Update()
        {
            bool isMoving = controller.directionX != 0 || controller.directionY != 0;

            if (!isMoving)
            {
                timer = 0f;
                transform.localPosition = originalPosition;
                return;
            }

            timer += Time.deltaTime;

            float x = Mathf.Cos(timer * bobSpeed) * bobAmount;
            float y = Mathf.Sin(timer * bobSpeed * 2f) * bobAmount;

            transform.localPosition = originalPosition + new Vector3(x, y, 0f);
        }
    }
}

