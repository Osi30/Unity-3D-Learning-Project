using UnityEngine;

public class PlayerControls : MonoBehaviour
{
    [SerializeField] private float playerSpeed = 5.0f;

    private CharacterController controller;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    public void MoveCharacter(Vector3 moveDirection)
    {
        Vector3 move = moveDirection * playerSpeed;
        controller.Move(move * Time.deltaTime);
    }
}
