using UnityEngine;

namespace MobilePerformance
{
    public class OptimizedCubeSpawner : MonoBehaviour
    {
        [Header("Spawn Settings")]
        [SerializeField] private int cubesCount = 50;
        [SerializeField] private float spacing = 2f;
        [SerializeField] private int cubesPerRow = 10;

        [Header("Optional Prefab")]
        [SerializeField] private GameObject cubePrefab;

        [SerializeField] private CubeDistanceManager distanceManager;

        private void Awake()
        {
            SpawnCubes();
        }

        private void SpawnCubes()
        {
            for (int i = 0; i < cubesCount; i++)
            {
                Vector3 position = GetCubePosition(i);
                GameObject cube = CreateCube(position, i);
                distanceManager.RegisterCube(cube);
            }
        }

        private Vector3 GetCubePosition(int index)
        {
            int x = index % cubesPerRow;
            int z = index / cubesPerRow;

            return new Vector3(x * spacing, 0f, z * spacing);
        }

        private GameObject CreateCube(Vector3 position, int index)
        {
            GameObject cube;

            if (cubePrefab != null)
            {
                cube = Instantiate(cubePrefab, position, Quaternion.identity, transform);
            }
            else
            {
                cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.transform.SetParent(transform);
                cube.transform.position = position;
            }

            cube.name = $"Cube {index + 1}";

            return cube;
        }
    }
}
