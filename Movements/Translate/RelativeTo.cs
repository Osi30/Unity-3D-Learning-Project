using UnityEngine;

public class RelativeTo : MonoBehaviour
{
    [SerializeField]
    private float speed = 1f;

    [SerializeField]
    private Vector3 direction = Vector3.forward;

    [SerializeField]
    private Transform relativeTo;

    private void Update()
    {
        transform.Translate(
            speed * Time.deltaTime * direction
            , relativeTo
            );
    }
}
