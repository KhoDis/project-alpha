using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Contraption
{
    [System.Serializable]
    public struct CubeData
    {
        public Vector3Int gridPosition;
        public CubeRotation rotation;

        public CubeData(Vector3Int gridPosition, CubeRotation rotation)
        {
            this.gridPosition = gridPosition;
            this.rotation = rotation;
        }
    }

    [RequireComponent(typeof(Rigidbody))]
    public class Contraption : MonoBehaviour
    {
        public Dictionary<Vector3Int, Cube> Cubes = new(); // Grid of cubes

        private void Awake()
        {   
            SetCubeGridPositions();

            FillAndValidateGrid();
        }

        private void FillAndValidateGrid()
        {
            foreach (Transform child in transform)
            {
                if (child.TryGetComponent(out Cube cube))
                {
                    if (Cubes.ContainsKey(cube.GridPosition))
                    {
                        throw new System.Exception("Contraption has duplicate cubes at grid position: " + cube.GridPosition);
                    }
                    Cubes[cube.GridPosition] = cube;
                }
            }

            if (Cubes.Count == 0)
            {
                throw new System.Exception("Contraption has no cubes");
            }
        }

        // Method to calculate and set grid positions (to be called in the editor script)
        public void SetCubeGridPositions()
        {
            foreach (Cube cube in GetComponentsInChildren<Cube>())
            {
                Vector3Int gridPos = CalculateGridPosition(cube.transform.localPosition);
                cube.GridPosition = gridPos;

                cube.transform.localPosition = (Vector3)gridPos * Constants.CUBE_SIZE;
            }
        }

        private Vector3Int CalculateGridPosition(Vector3 localPos)
        {
            return Vector3Int.RoundToInt(localPos / Constants.CUBE_SIZE);
        }
    }
}
