using UnityEngine;

public class TestSmoothDamp : MonoBehaviour
{
    [SerializeField] private Transform target;

    [Tooltip("Time to reach the target")]
    [SerializeField] private float smoothTime = 0.2f;
    [SerializeField] private float maxSpeed = Mathf.Infinity;
    [SerializeField] private Vector3 currentVelocity = Vector3.zero;

    private void Update()
    {
        transform.position = Vector3.SmoothDamp(
            transform.position,
            target.position,
            ref currentVelocity,
            smoothTime,
            maxSpeed,
            Time.deltaTime // still default if not write this param
        );
    }
}
