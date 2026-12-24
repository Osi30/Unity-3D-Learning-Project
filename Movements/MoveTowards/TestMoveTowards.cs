using UnityEngine;

public class TestMoveTowards : MonoBehaviour
{
    [SerializeField] private Transform targetTransform;
    [SerializeField] private float speed = 1f;

    private void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetTransform.position,
            speed * Time.deltaTime
            );
    }
}
