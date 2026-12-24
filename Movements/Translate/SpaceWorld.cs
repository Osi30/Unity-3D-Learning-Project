using UnityEngine;

public class SpaceWorld : MonoBehaviour
{
    [SerializeField]
    private float speed = 1f;

    [SerializeField]
    private Vector3 direction = Vector3.forward;

    private void Update()
    {
        transform.Translate(
            speed * Time.deltaTime * direction,
            Space.World
            );
    }
}
