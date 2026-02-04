using System.Collections.Generic;
using UnityEngine;

public class PlanetGravity : MonoBehaviour
{
    [Header("Newtonian grav")]
    [SerializeField] private float gravitationalConstant; // g force
    [SerializeField] private float planetMass; 
    [SerializeField] private float minDistance = 1.5f;
    [SerializeField] private bool affectAllRigidbodies = true;

    private readonly HashSet<Rigidbody> bodiesInGravitationField = new();

    private void OnTriggerEnter(Collider other)
    {
        var rb = other.attachedRigidbody;
        if (!rb) return;

        if (!affectAllRigidbodies && rb.isKinematic) return; //just iin case
        bodiesInGravitationField.Add(rb);
    }

    private void OnTriggerExit(Collider other)
    {
        var rb = other.attachedRigidbody;
        if (!rb) return;
        bodiesInGravitationField.Remove(rb);
    }
    
    private void FixedUpdate()
    {
        Vector3 center = transform.position;

        foreach (var rb in bodiesInGravitationField)
        {
            if (!rb) continue;

            Vector3 toCenter = center - rb.position;
            float distance = Mathf.Max(minDistance, toCenter.magnitude);
            
            Vector3 direction = toCenter.normalized;
            float gravForce = gravitationalConstant * planetMass * rb.mass / (distance * distance);
            
            rb.AddForce(direction * gravForce, ForceMode.Force); // force mode force? 

            if (rb.TryGetComponent<RobotBody>(out var robotBody))
            {
                robotBody.CurrentGravityDirection = direction;
            }
        }
    }
}
