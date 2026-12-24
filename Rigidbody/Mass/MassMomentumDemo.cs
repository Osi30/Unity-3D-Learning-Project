using UnityEngine;
using UnityEngine.InputSystem;

public class MassMomentumDemo : MonoBehaviour
{
    [SerializeField] private float launchSpeed = 10f;
    [SerializeField] private Rigidbody cubeLight;
    [SerializeField] private Rigidbody cubeHeavy;

    #region Setup Input Callbacks

    private MassInput inputActions;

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
        cubeLight.linearVelocity = Vector3.forward * launchSpeed;
        cubeHeavy.linearVelocity = Vector3.forward * launchSpeed;
    }

    #region Reset

    [Header("Reset")]
    [SerializeField] private Rigidbody targetA;
    [SerializeField] private Rigidbody targetB;

    private Rigidbody[] _bodies;
    private Vector3[] _startPositions;

    private void Awake()
    {
        _bodies = new[] { cubeLight, targetA, cubeHeavy, targetB };
        _startPositions = new Vector3[_bodies.Length];

        for (int i = 0; i < _bodies.Length; i++)
        {
            _startPositions[i] = _bodies[i].position;
        }

        inputActions = new();
    }

    private void ResetDemo(InputAction.CallbackContext _)
    {
        for (int i = 0; i < _bodies.Length; i++)
        {
            _bodies[i].linearVelocity = Vector3.zero;
            _bodies[i].angularVelocity = Vector3.zero;
            _bodies[i].position = _startPositions[i];
            _bodies[i].rotation = Quaternion.identity;
        }
    }

    #endregion
}