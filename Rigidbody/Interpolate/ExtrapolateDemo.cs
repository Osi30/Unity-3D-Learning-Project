
using UnityEngine;
using UnityEngine.InputSystem;

public class ExtrapolateDemo : MonoBehaviour
{
    [SerializeField] private float launchSpeed = 25f;
    [SerializeField] private Rigidbody sphereInterpolate;
    [SerializeField] private Rigidbody sphereExtrapolate;

    #region Setup Input Callbacks

    private Rigidbody[] _spheres;
    private Vector3[] _startPositions;
    private MassInput inputActions;

    private void Awake()
    {
        inputActions = new();
        _spheres = new[] { sphereInterpolate, sphereExtrapolate };
        _startPositions = new Vector3[_spheres.Length];

        for (int i = 0; i < _spheres.Length; i++)
        {
            _startPositions[i] = _spheres[i].position;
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
        sphereInterpolate.linearVelocity = Vector3.forward * launchSpeed;
        sphereExtrapolate.linearVelocity = Vector3.forward * launchSpeed;
    }

    #region Reset

    private void ResetDemo(InputAction.CallbackContext _)
    {
        for (int i = 0; i < _spheres.Length; i++)
        {
            _spheres[i].linearVelocity = Vector3.zero;
            _spheres[i].angularVelocity = Vector3.zero;
            _spheres[i].position = _startPositions[i];
            _spheres[i].rotation = Quaternion.identity;
        }
    }

    #endregion
}

