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

            FillGrid();

            if (Cubes.Count == 0)
            {
                throw new System.Exception("Contraption has no cubes");
            }
        }

        private void FillGrid()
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
        }

        // Method to calculate and set grid positions (to be called in the editor script)
        public void SetCubeGridPositions()
        {
            foreach (Transform child in transform)
            {
                if (child.TryGetComponent(out Cube cube))
                {
                    // Set grid position
                    Vector3 localPos = child.localPosition;
                    Vector3Int gridPos = Vector3Int.RoundToInt(localPos / Constants.CUBE_SIZE);
                    cube.GridPosition = gridPos;
                    Debug.Log("Calculated Position: " + gridPos);

                    // Update local position
                    child.localPosition = (Vector3)gridPos * Constants.CUBE_SIZE;
                }
            }
        }
    }
}
