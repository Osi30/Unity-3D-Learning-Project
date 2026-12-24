using UnityEngine;
using UnityEngine.InputSystem;

public class CollisionStaticWallDemo : MonoBehaviour
{
    [SerializeField] private float cubeSpeed = 100f;
    [SerializeField] private Rigidbody cubeDiscrete;
    [SerializeField] private Rigidbody cubeContinuous;

    #region Setup Input Callbacks

    private Rigidbody[] _bullets;
    private Vector3[] _startPositions;
    private MassInput inputActions;

    private void Awake()
    {
        inputActions = new();
        _bullets = new[] { cubeDiscrete, cubeContinuous };
        _startPositions = new Vector3[_bullets.Length];

        for (int i = 0; i < _bullets.Length; i++)
        {
            _startPositions[i] = _bullets[i].position;
        }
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
        cubeDiscrete.linearVelocity = Vector3.forward * cubeSpeed;
        cubeContinuous.linearVelocity = Vector3.forward * cubeSpeed;
    }

    #region Reset

    private void ResetDemo(InputAction.CallbackContext _)
    {
        for (int i = 0; i < _bullets.Length; i++)
        {
            _bullets[i].linearVelocity = Vector3.zero;
            _bullets[i].angularVelocity = Vector3.zero;
            _bullets[i].position = _startPositions[i];
            _bullets[i].rotation = Quaternion.identity;
        }
    }

    #endregion
}
