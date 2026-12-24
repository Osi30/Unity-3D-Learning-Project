using UnityEngine;

public class DirectlyDemo : MonoBehaviour
{
    [SerializeField] private Vector3 inputDirection = Vector3.forward;
    [SerializeField] private float moveSpeed;

    private void Update()
    {
        transform.position += moveSpeed * Time.deltaTime * inputDirection;
    }
}
