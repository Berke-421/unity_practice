using UnityEngine;

namespace BerkeAdam.ModularLightingSystem
{
    public class StreetLight : MonoBehaviour
    {
        [SerializeField] private TimeCycle timeCycle;

        private Light streetLight;
        void Start()
        {
            timeCycle = FindFirstObjectByType<TimeCycle>();
            streetLight = GetComponent<Light>();
        }
        // Update is called once per frame
        void Update()
        {
            if (timeCycle != null)
            {
                if (timeCycle.night || timeCycle.evening)
                    streetLight.enabled = true;
                else
                    streetLight.enabled = false;
            }
        }
    }

}

