using UnityEngine;

public class SimpleRotateTowards : MonoBehaviour
{
    [SerializeField] private Transform start;
    [SerializeField] private Transform end;
    [SerializeField] private float rotateSpeed = 1f;
    [SerializeField] private float radiusSpeed = 2f;

    private void Start()
    {
        transform.position = start.position;
    }

    void Update()
    {
        transform.position = Vector3.RotateTowards(
            transform.position,
            end.position,
            rotateSpeed * Time.deltaTime,
            radiusSpeed * Time.deltaTime
            );
    }
}
