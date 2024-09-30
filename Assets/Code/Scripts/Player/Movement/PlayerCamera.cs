using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Player
{
    public class PlayerCamera : MonoBehaviour
    {
        public float SensitivityX = 100f;
        public float SensitivityY = 100f;

        public Transform Orientation;

        private float rotationX;
        private float rotationY;

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            if (Input.GetKey(KeyCode.X))
            {
                return;
            }

            // Get mouse input
            float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * SensitivityX;
            float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * SensitivityY;

            rotationY += mouseX;
            rotationX -= mouseY;

            // Clamp vertical rotation
            rotationX = Mathf.Clamp(rotationX, -90f, 90f);

            // Rotate camera and orientation
            transform.rotation = Quaternion.Euler(rotationX, rotationY, 0);
            Orientation.rotation = Quaternion.Euler(0, rotationY, 0);
        }
    }
}