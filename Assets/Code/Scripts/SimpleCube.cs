using System.Collections;
using UnityEngine;

namespace Project.Contraption
{
    public class SimpleCube : Cube
    {
        protected override FaceMask AttachableFaces => FaceMask.All;

        private void Awake()
        {
            Debug.Log("GridPosition: " + GridPosition);
        }
    }
}