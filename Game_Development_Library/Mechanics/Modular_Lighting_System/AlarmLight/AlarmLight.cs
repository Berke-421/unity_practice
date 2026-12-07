using UnityEngine;

namespace BerkeAdam.ModularLightingSystem
{
    public class AlarmLight : MonoBehaviour
    {
        [SerializeField] private float rotationSpeed = 400f; // Speed of rotation in degrees per second
        void Update()
        {
            transform.Rotate(Vector3.up * Time.deltaTime * rotationSpeed);
        }
    }

}
