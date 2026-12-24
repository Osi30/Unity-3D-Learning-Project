using UnityEngine;
using UnityEngine.InputSystem;

public class LayersDemo : MonoBehaviour
{
    [SerializeField] private float launchSpeed = 10f;
    [SerializeField] private Rigidbody[] cubes;
    [SerializeField] private Rigidbody include;
    [SerializeField] private Rigidbody exclude;
    [SerializeField] private Rigidbody both;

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
        for (int i = 0; i < cubes.Length; i++)
        {
            cubes[i].linearVelocity = Vector3.forward * launchSpeed;
        }
    }

    #region Reset

    private Rigidbody[] _bodies;
    private Vector3[] _startPositions;
    private Vector3[] _startCubePositions;

    private void Awake()
    {
        _bodies = new[] { include, exclude, both };
        _startPositions = new Vector3[_bodies.Length];
        _startCubePositions = new Vector3[cubes.Length];

        for (int i = 0; i < _bodies.Length; i++)
        {
            _startPositions[i] = _bodies[i].position;
        }

        for (int i = 0; i < cubes.Length; i++)
        {
            _startCubePositions[i] = cubes[i].position;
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

        for (int i = 0; i < cubes.Length; i++)
        {
            cubes[i].linearVelocity = Vector3.zero;
            cubes[i].angularVelocity = Vector3.zero;
            cubes[i].position = _startCubePositions[i];
            cubes[i].rotation = Quaternion.identity;
        }
    }

    #endregion
}
