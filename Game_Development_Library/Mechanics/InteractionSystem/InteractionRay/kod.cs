using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class InteractionRay : MonoBehaviour
{
    [System.Serializable]
    public class InteractionRayEvent
    {
        public string eventName;
        public LayerMask layerMask;
        public float rayDistance = 10f;
        [HideInInspector] public bool isHit;
    }


    [SerializeField] private List<InteractionRayEvent> interactionRayEvents = new List<InteractionRayEvent>();

    void Start()
    {

    }
     
    void Update()
    {
        if (transform.parent)
        {
            transform.position = transform.parent.position;
            foreach (var Event in interactionRayEvents)
            {
                Event.isHit = Physics.Raycast(
                    transform.parent.position,
                    transform.parent.forward,
                    Event.rayDistance,
                    Event.layerMask
                );

                if (Event.isHit)
                {
                    Debug.Log($"Event {Event.eventName} is hit: {Event.isHit}");
                }
            }

            Debug.DrawRay(transform.parent.position, transform.parent.forward * 10f, Color.red);
        }

        else
        {
            Debug.LogWarning("InteractionRay has no parent object. Please attach it to a parent object.");
        }
    }
}

