using UnityEngine;

public class MoveWithLerp : MonoBehaviour
{
    [Range(-0.5f, 1.5f)]
    [SerializeField] private float t = 0f;
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;

    void Update()
    {
        transform.position = Vector3.Lerp(
            pointA.position,
            pointB.position,
            t);
    }
}
