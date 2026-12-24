using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpeculativeDemo : MonoBehaviour
{
    [SerializeField] private Vector3 diagonalVelocity = new(40f, 0f, 80f);
    [SerializeField] private Rigidbody sphereContDynamic;
    [SerializeField] private Rigidbody sphereSpeculative;
    [SerializeField] private Rigidbody wallA;
    [SerializeField] private Rigidbody wallB;

    #region Setup Input Callbacks

    private Rigidbody[] _spheres;
    private Vector3[] _startPositions;
    private readonly List<Vector3> _dynamicTrail = new();
    private readonly List<Vector3> _speculativeTrail = new();
    private MassInput inputActions;
    private bool _isLaunched;

    private void Awake()
    {
        inputActions = new();
        _spheres = new[] { sphereContDynamic, sphereSpeculative, wallA, wallB };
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
        _dynamicTrail.Clear();
        _speculativeTrail.Clear();
        _isLaunched = true;

        sphereContDynamic.linearVelocity = diagonalVelocity;
        sphereSpeculative.linearVelocity = diagonalVelocity;
    }

    private void FixedUpdate()
    {
        if (!_isLaunched) return;

        // Lưu lại quỹ đạo thực tế để vẽ đường so sánh trên Scene View
        if (_dynamicTrail.Count < 40)
        {
            _dynamicTrail.Add(sphereContDynamic.position);
            _speculativeTrail.Add(sphereSpeculative.position);
        }
    }

    #region Reset & Gizmos

    private void ResetDemo(InputAction.CallbackContext _)
    {
        _isLaunched = false;
        _dynamicTrail.Clear();
        _speculativeTrail.Clear();

        for (int i = 0; i < _spheres.Length; i++)
        {
            _spheres[i].linearVelocity = Vector3.zero;
            _spheres[i].angularVelocity = Vector3.zero;
            _spheres[i].position = _startPositions[i];
            _spheres[i].rotation = Quaternion.identity;
        }
    }

    private void OnDrawGizmos()
    {
        DrawTrail(_dynamicTrail, Color.green);
        DrawTrail(_speculativeTrail, Color.red);
    }

    private void DrawTrail(List<Vector3> points, Color color)
    {
        Gizmos.color = color;
        for (int i = 1; i < points.Count; i++)
        {
            Gizmos.DrawLine(points[i - 1], points[i]);
        }
    }

    #endregion
}
