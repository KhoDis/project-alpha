using System.Collections;
using UnityEditor;
using UnityEngine;

namespace Project.Contraption
{
    public class SimpleCube : Cube
    {
        protected override FaceMask AttachableFaces => FaceMask.All;

        protected override float GetWeight => 1f;

        // OnDrawGizmos draw position in the grid
        private void OnDrawGizmos()
        {
            // Draw text at the grid position
            Handles.Label(transform.position, GridPosition.ToString());
        }
    }
}