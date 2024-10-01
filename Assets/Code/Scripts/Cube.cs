using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Contraption
{
    [System.Flags]
    public enum CubeFace : byte
    {
        None = 0,     // 000000
        Front = 1 << 0, // 000001
        Back = 1 << 1, // 000010
        Top = 1 << 2, // 000100
        Bottom = 1 << 3, // 001000
        Left = 1 << 4, // 010000
        Right = 1 << 5  // 100000
    }

    public readonly struct FaceMask
    {
        private readonly byte value;

        public FaceMask(byte value)
            => this.value = value;

        public readonly bool Contains(CubeFace face)
            => (value & (byte)face) != 0;

        public void Add(CubeFace face)
            => new FaceMask((byte)(value | (byte)face));

        public void Remove(CubeFace face)
            => new FaceMask((byte)(value & ~(byte)face));

        public static readonly FaceMask All = new(0xFF);
    }

    public enum RotationAngle
    {
        None = 0,   // 0
        Right = 1,  // 90
        Flip = 2,   // 180
        Left = 3    // 270
    }

    public readonly struct CubeRotation
    {
        private readonly RotationAngle _x;
        private readonly RotationAngle _y;
        private readonly RotationAngle _z;

        public CubeRotation(RotationAngle x, RotationAngle y, RotationAngle z)
        {
            _x = x;
            _y = y;
            _z = z;
        }

        public RotationAngle X
        {
            get => _x;
        }

        public RotationAngle Y
        {
            get => _y;
        }

        public RotationAngle Z
        {
            get => _z;
        }


        public readonly CubeFace RotateFace(CubeFace face)
        {
            CubeFace rotatedFace = face;

            // Apply X-axis rotation
            for (int i = 0; i < (int)_x; i++)
            {
                rotatedFace = RotateX(rotatedFace);
            }

            // Apply Y-axis rotation
            for (int i = 0; i < (int)_y; i++)
            {
                rotatedFace = RotateY(rotatedFace);
            }

            // Apply Z-axis rotation
            for (int i = 0; i < (int)_z; i++)
            {
                rotatedFace = RotateZ(rotatedFace);
            }

            return rotatedFace;
        }

        private readonly CubeFace RotateX(CubeFace face)
        {
            // Rotate around X-axis
            return face switch
            {
                CubeFace.Top => CubeFace.Back,
                CubeFace.Back => CubeFace.Bottom,
                CubeFace.Bottom => CubeFace.Front,
                CubeFace.Front => CubeFace.Top,
                _ => face // Left and Right stay the same
            };
        }

        private readonly CubeFace RotateY(CubeFace face)
        {
            // Rotate around Y-axis
            return face switch
            {
                CubeFace.Front => CubeFace.Right,
                CubeFace.Right => CubeFace.Back,
                CubeFace.Back => CubeFace.Left,
                CubeFace.Left => CubeFace.Front,
                _ => face // Top and Bottom stay the same
            };
        }

        private readonly CubeFace RotateZ(CubeFace face)
        {
            // Rotate around Z-axis
            return face switch
            {
                CubeFace.Top => CubeFace.Left,
                CubeFace.Left => CubeFace.Bottom,
                CubeFace.Bottom => CubeFace.Right,
                CubeFace.Right => CubeFace.Top,
                _ => face // Front and Back stay the same
            };
        }

        // Convert the CubeRotation to a Quaternion
        public Quaternion ToQuaternion()
        {
            // Convert each RotationAngle to degrees
            float xDegrees = (int)_x * 90f;
            float yDegrees = (int)_y * 90f;
            float zDegrees = (int)_z * 90f;

            // Return the Quaternion created from Euler angles
            return Quaternion.Euler(xDegrees, yDegrees, zDegrees);
        }
    }

    public abstract class Cube : MonoBehaviour
    {
        // Contraption fields
        [SerializeField] private Vector3Int _position; // Grid position
        private CubeRotation _rotation; // Rotation

        public Vector3Int GridPosition { get => _position; set => _position = value; }
        public CubeRotation Rotation { get => _rotation; set => _rotation = value; }

        protected abstract FaceMask AttachableFaces { get; }
        protected abstract float GetWeight { get; }

        public FaceMask GetAttachableFaces()
        {
            FaceMask rotatedFaces = new(0); // Empty FaceSet to store rotated faces

            // Check each face and apply rotation if it's attachable
            foreach (CubeFace face in Enum.GetValues(typeof(CubeFace)))
            {
                if (AttachableFaces.Contains(face))
                {
                    // Apply the cube's current rotation to the face
                    CubeFace rotatedFace = _rotation.RotateFace(face);
                    rotatedFaces.Add(rotatedFace);
                }
            }

            return rotatedFaces; // Return the rotated attachable faces
        }

        public Contraption GetContraption()
        {
            return transform.parent.GetComponent<Contraption>();
        }
        public void UpdateTransform()
        {
            // Update transform based on grid position and rotation
            transform.localPosition = (Vector3)GridPosition * Constants.CUBE_SIZE;
            transform.localRotation = Rotation.ToQuaternion();
        }
    }
}