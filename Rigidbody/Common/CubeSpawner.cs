using System.Collections;
using UnityEngine;

public class CubeSpawner : MonoBehaviour
{
    [Header("Cấu hình Spawn")]
    [SerializeField] private GameObject _cubePrefab;
    [SerializeField] private int _spawnCount = 5;
    [SerializeField] private float _spawnInterval = 0.5f;

    private void Start()
    {
        StartCoroutine(SpawnCubesRoutine());
    }

    private IEnumerator SpawnCubesRoutine()
    {
        for (int i = 0; _spawnCount > i; i++)
        {
            SpawnCube();
            yield return new WaitForSeconds(_spawnInterval);
        }
    }

    private void SpawnCube()
    {
        GameObject cube;

        if (_cubePrefab != null)
        {
            cube = Instantiate(_cubePrefab, transform.position, Quaternion.identity);
        }
        else
        {
            cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.transform.position = transform.position;
        }

        // Kiểm tra và gắn BoxCollider nếu chưa có
        if (cube.GetComponent(typeof(BoxCollider)) == null)
        {
            cube.AddComponent(typeof(BoxCollider));
        }

        // Kiểm tra và gắn Rigidbody để vật rơi xuống
        Rigidbody rb = cube.GetComponent(typeof(Rigidbody)) as Rigidbody;
        if (rb == null)
        {
            rb = cube.AddComponent(typeof(Rigidbody)) as Rigidbody;
        }

        rb.useGravity = true;
    }
}
