using NUnit.Framework;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MobilePerformance
{
    public class CubeDistanceManager : MonoBehaviour
    {
        private List<GameObject> cubes;
        private StringBuilder logBuilder;

        private void Awake()
        {
            cubes = new List<GameObject>();
            logBuilder = new StringBuilder();
        }

        public void RegisterCube(GameObject cube)
        {
            cubes.Add(cube);
        }

        public void Update()
        {
            CalculateDistances();
            PrintAllDistances();
        }

        private void CalculateDistances()
        {
            for (int i = 0; i < cubes.Count; i++)
            {
                GameObject cubeA = cubes[i];
                for (int j = i + 1; j < cubes.Count; j++)
                {
                    GameObject cubeB = cubes[j];
                    float distance = Vector3.Distance(cubeA.transform.position, cubeB.transform.position);
                    logBuilder.AppendLine($"Distance between {cubeA.name} and {cubeB.name}: {distance}");
                }
            }
        }

        private void PrintAllDistances()
        {
            logBuilder.AppendLine("All distances calculated:");
            Debug.Log(logBuilder.ToString());
            logBuilder.Clear();
        }


    }
}
