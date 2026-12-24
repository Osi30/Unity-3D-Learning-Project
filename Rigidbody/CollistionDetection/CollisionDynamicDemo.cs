using UnityEngine;
using UnityEngine.InputSystem;

public class CollisionDynamicDemo : MonoBehaviour
{
    [SerializeField] private float cubeSpeed = 150f;
    [SerializeField] private Rigidbody cubeContinuous;
    [SerializeField] private Rigidbody cubeContDynamic;
    [SerializeField] private Rigidbody wallA;
    [SerializeField] private Rigidbody wallB;

    #region Setup Input Callbacks

    private Rigidbody[] _allBodies;
    private Vector3[] _startPositions;
    private MassInput inputActions;

    private void Awake()
    {
        inputActions = new();
        _allBodies = new[] { cubeContinuous, cubeContDynamic, wallA, wallB };
        _startPositions = new Vector3[_allBodies.Length];

        for (int i = 0; i < _allBodies.Length; i++)
        {
            _startPositions[i] = _allBodies[i].position;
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
        cubeContinuous.linearVelocity = Vector3.forward * cubeSpeed;
        cubeContDynamic.linearVelocity = Vector3.forward * cubeSpeed;
    }

    #region Reset

    private void ResetDemo(InputAction.CallbackContext _)
    {
        for (int i = 0; i < _allBodies.Length; i++)
        {
            _allBodies[i].linearVelocity = Vector3.zero;
            _allBodies[i].angularVelocity = Vector3.zero;
            _allBodies[i].position = _startPositions[i];
            _allBodies[i].rotation = Quaternion.identity;
        }
    }

    #endregion
}
