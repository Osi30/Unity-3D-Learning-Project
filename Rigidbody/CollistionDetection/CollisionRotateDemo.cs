using UnityEngine;
using UnityEngine.InputSystem;

public class CollisionRotateDemo : MonoBehaviour
{
    [SerializeField] private float spinSpeed = 65f;
    [SerializeField] private Rigidbody cubeDynamic;
    [SerializeField] private Rigidbody cubeSpeculative;
    [SerializeField] private Rigidbody ballA;
    [SerializeField] private Rigidbody ballB;

    #region Setup Input Callbacks

    private Rigidbody[] _allBodies;
    private Vector3[] _startPositions;
    private MassInput inputActions;

    private void Awake()
    {
        inputActions = new();
        _allBodies = new[] { cubeDynamic, cubeSpeculative, ballA, ballB };
        _startPositions = new Vector3[_allBodies.Length];

        // Mở giới hạn vận tốc góc mặc định để thanh xoay đủ nhanh gây ra lỗi tunneling
        cubeDynamic.maxAngularVelocity = 100f;
        cubeSpeculative.maxAngularVelocity = 100f;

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
        cubeDynamic.angularVelocity = Vector3.up * spinSpeed;
        cubeSpeculative.angularVelocity = Vector3.up * spinSpeed;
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
