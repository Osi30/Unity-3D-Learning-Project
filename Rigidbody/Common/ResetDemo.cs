using UnityEngine;
using UnityEngine.InputSystem;

public class ResetDemo : MonoBehaviour
{
    [SerializeField] private Rigidbody target;

    private Vector3 origin;
    private MassInput inputActions;

    private void Awake()
    {
        inputActions = new();
        origin = target.position;
    }

    private void OnEnable()
    {
        inputActions.Enable();
        inputActions.Gameplay.Reset.performed += ResetTarget;
    }

    private void OnDisable()
    {
        inputActions.Gameplay.Reset.performed -= ResetTarget;
        inputActions.Disable();
    }

    private void ResetTarget(InputAction.CallbackContext _)
    {
        target.linearVelocity = Vector3.zero;
        target.angularVelocity = Vector3.zero;
        target.position = origin;
        target.rotation = Quaternion.identity;
    }
}
