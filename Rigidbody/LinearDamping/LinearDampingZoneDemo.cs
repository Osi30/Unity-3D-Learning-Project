using UnityEngine;

[RequireComponent(typeof(Collider))]
public class LinearDampingZoneDemo : MonoBehaviour
{
    [Header("Zone Configs")]
    [SerializeField] private float zoneLinearDamping = 5f;

    private float originalDamping = 0f;

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        originalDamping = rb.linearDamping;
        rb.linearDamping = zoneLinearDamping;
    }

    private void OnTriggerExit(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        rb.linearDamping = originalDamping;
        originalDamping = 0f;
    }
}