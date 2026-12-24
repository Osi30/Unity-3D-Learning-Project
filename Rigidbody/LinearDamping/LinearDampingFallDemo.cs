using UnityEngine;
using UnityEngine.InputSystem;

public class LinearDampingFallDemo : MonoBehaviour
{
    [Header("Vật thể thả rơi từ trên cao")]
    [SerializeField] private Rigidbody sphereZero;
    [SerializeField] private Rigidbody sphereMedium;
    [SerializeField] private Rigidbody sphereHigh;

    [Header("Điều khiển")]
    [SerializeField] private Key resetKey = Key.R;

    private Rigidbody[] _spheres;
    private Vector3[] _startPositions;

    private void Awake()
    {
        _spheres = new[] { sphereZero, sphereMedium, sphereHigh };
        _startPositions = new Vector3[_spheres.Length];

        for (int i = 0; i < _spheres.Length; i++)
        {
            _startPositions[i] = _spheres[i].position;
        }
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard[resetKey].wasPressedThisFrame)
            ResetDemo();
    }

    private void ResetDemo()
    {
        for (int i = 0; i < _spheres.Length; i++)
        {
            _spheres[i].linearVelocity = Vector3.zero;
            _spheres[i].angularVelocity = Vector3.zero;
            _spheres[i].position = _startPositions[i];
            _spheres[i].rotation = Quaternion.identity;
        }
    }
}