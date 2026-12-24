using UnityEngine;
using UnityEngine.InputSystem;

public class MoveDemo : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float force = 5f;
    [SerializeField] private Vector3 direction = Vector3.forward;
    [SerializeField] private Rigidbody forceCube;
    [SerializeField] private Rigidbody moveCube;

    #region Setup Input Callbacks

    private Vector3 _startPosition;
    private MassInput inputActions;
    private bool _isMoving;

    private void Awake()
    {
        inputActions = new();
        _startPosition = moveCube.position;
    }

    private void OnEnable()
    {
        inputActions.Enable();
        inputActions.Gameplay.Reset.performed += ResetDemo;
        inputActions.Gameplay.Play.performed += Launch;
    }

    private void OnDisable()
    {
        inputActions.Gameplay.Reset.performed -= ResetDemo;
        inputActions.Gameplay.Play.performed -= Launch;
        inputActions.Disable();
    }

    #endregion

    private void Launch(InputAction.CallbackContext _)
    {
        _isMoving = true;
        forceCube.AddForce(Vector3.up * force, ForceMode.Impulse);
    }

    private void FixedUpdate()
    {
        if (!_isMoving) return;

        Vector3 nextPos = moveCube.position + direction * (moveSpeed * Time.fixedDeltaTime);
        moveCube.MovePosition(nextPos);
    }

    #region Reset

    private void ResetDemo(InputAction.CallbackContext _)
    {
        _isMoving = false;
        if (!moveCube.isKinematic)
        {
            moveCube.linearVelocity = Vector3.zero;
            moveCube.angularVelocity = Vector3.zero;
        }
        moveCube.position = _startPosition;
        moveCube.rotation = Quaternion.identity;
    }

    #endregion
}
