using System;
using UnityEngine;

namespace BerkeAdam.ModularLightingSystem
{
    public class Area : MonoBehaviour
    {      
        [HideInInspector] public bool hasMoved;
        private Vector3 previousPosition;

        public MotionSensorLight motionSensorLight;


        void Update()
        {
            Collider[] colliders = Physics.OverlapSphere(transform.position, motionSensorLight.radius, ~motionSensorLight.ignoredLayers);

            foreach (Collider collider in colliders)
            {          
                if (previousPosition != collider.transform.position)
                {
                    hasMoved = true;
                }

                previousPosition = collider.transform.position;

                Debug.Log("Collider: " + collider.name + " Position: " + collider.transform.position + " Previous: " + previousPosition);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.DrawWireSphere(transform.position, motionSensorLight.radius);
        }
    }
}
