using UnityEngine;

public class SlerpArcMover : MonoBehaviour
{
    [SerializeField] private Transform start;
    [SerializeField] private Transform end;

    [Range(0f, 1f)]
    [SerializeField] private float t = 0f;

    void Update()
    {
        transform.position = Vector3.Slerp(
            start.position,
            end.position,
            t);
    }
}
