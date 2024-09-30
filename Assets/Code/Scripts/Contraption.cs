using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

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

    public class Contraption : MonoBehaviour
    {
        [SerializeField]
        private CubeData[] cubeDataArray;  // Serialized in editor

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
            // Clear existing cubes
            Cubes.Clear();

            foreach (CubeData data in cubeDataArray)
            {
                Cube cubeInstance = InstantiateCubeAt(data.gridPosition, data.rotation);
                Cubes[data.gridPosition] = cubeInstance;
            }
        }

        private Cube InstantiateCubeAt(Vector3Int position, CubeRotation rotation)
        {
            // Your logic to instantiate and configure the Cube based on grid position and rotation
            foreach (Transform child in transform)
            {
                if (child.TryGetComponent(out Cube cube))
                {
                    cube.GridPosition = position;
                    cube.Rotation = rotation;
                    cube.UpdateTransform();
                    return cube;
                }
            }

            throw new System.Exception("No cube prefab found to instantiate.");
        }

        public Cube[] GetCubes() => transform.GetComponentsInChildren<Cube>();

        //private void FillGrid()
        //{
        //    foreach (Transform child in transform)
        //    {
        //        if (child.TryGetComponent(out Cube cube))
        //        {
        //            if (Cubes.ContainsKey(cube.GridPosition))
        //            {
        //                throw new System.Exception("Contraption has duplicate cubes at grid position: " + cube.GridPosition);
        //            }
        //            Cubes[cube.GridPosition] = cube;
        //        }
        //    }
        //}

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
