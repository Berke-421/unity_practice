using UnityEngine;

namespace BerkeAdam.ModularLightingSystem
{
    public class MotionSensorLight : MonoBehaviour
    {
        private Light lamp;

        private Renderer objectRenderer;
        [SerializeField] private Material offColor;
        [SerializeField] private Material onColor;

        public Area area;
        public float radius = 2.3f;
        public LayerMask ignoredLayers;
        [SerializeField] private float lightOnDuration = 5f;

        private float time = 0f;

        private void Awake()
        {
            objectRenderer = transform.GetComponent<Renderer>();
            lamp = transform.GetChild(0).GetComponent<Light>();
        }

        void Update()
        {
            if (area.hasMoved)
            {
                lamp.enabled = true;
                objectRenderer.material = onColor;

                time += Time.deltaTime;

                if (time >= lightOnDuration)
                {
                    lamp.enabled = false;
                    area.hasMoved = false;
                    objectRenderer.material = offColor;
                    time = 0f;
                }
            }
        }
    }
}
