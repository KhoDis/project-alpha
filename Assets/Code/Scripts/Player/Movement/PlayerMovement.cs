using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Player
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement")]
        public float SpeedLimit = 10f;
        private float _moveSpeed = 5f;
        public float WalkSpeed = 5f;
        public float SprintSpeed = 10f;

        public float GroundDrag = 6f;

        [Header("Jumping")]
        public float JumpForce = 1.0f;
        public float JumpCooldown = 0.5f;
        public float AirDragMultiplier = 0.4f;
        private bool _canJump = true;

        [Header("Crouching")]
        public float CrouchSpeed = 2.5f;
        public float CrouchYScale = 0.5f;
        private float _startYScale = 1f;

        [Header("Ground Checking")]
        public float PlayerHeight = 2f;
        public LayerMask GroundLayer;
        private bool _isGrounded;

        [Header("Slope Handling")]
        public float MaxSlopeAngle = 35f;
        private RaycastHit _slopeHit;
        private bool _isExitingSlope;

        public Transform Orientation;

        private float _horizontalInput;
        private float _verticalInput;

        private Vector3 _moveDirection;

        private Rigidbody _rb;


        private MovementState _state;
        public enum MovementState
        {
            Walking,
            Sprinting,
            Air,
            Crouching
        }

        private void Start()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.freezeRotation = true;

            _canJump = true;

            _startYScale = transform.localScale.y;
        }

        private void Update()
        {
            SetInput();
            SpeedControl();
            HandleState();

            _isGrounded = Physics.Raycast(transform.position, Vector3.down, PlayerHeight * 0.5f + 0.2f, GroundLayer);

            _rb.drag = _isGrounded ? GroundDrag : 0;
        }

        private void FixedUpdate()
        {
            MovePlayer();
        }

        private void HandleState()
        {
            if (Input.GetButton("Crouch"))
            {
                _state = MovementState.Crouching;
                _moveSpeed = CrouchSpeed;
            }
            else if (_isGrounded && Input.GetButton("Sprint"))
            {
                _state = MovementState.Sprinting;
                _moveSpeed = SprintSpeed;
            }
            else if (_isGrounded)
            {
                _state = MovementState.Walking;
                _moveSpeed = WalkSpeed;
            }
            else
            {
                _state = MovementState.Air;
            }
        }

        private void SetInput()
        {
            _horizontalInput = Input.GetAxisRaw("Horizontal");
            _verticalInput = Input.GetAxisRaw("Vertical");

            if (Input.GetButtonDown("Jump") && _canJump && _isGrounded)
            {
                _canJump = false;
                Jump();
                Invoke(nameof(ResetJump), JumpCooldown);
            }

            if (Input.GetButtonDown("Crouch"))
            {
                transform.localScale = new Vector3(transform.localScale.x, CrouchYScale, transform.localScale.z);
                _rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);
            }

            if (Input.GetButtonUp("Crouch"))
            {
                transform.localScale = new Vector3(transform.localScale.x, _startYScale, transform.localScale.z);
            }
        }

        private void MovePlayer()
        {
            // Calculate movement direction (walk forward or strafe)
            _moveDirection = Orientation.forward * _verticalInput + Orientation.right * _horizontalInput;

            // Apply movement
            if (IsOnSlope() && !_isExitingSlope)
            {
                _rb.AddForce(_moveSpeed * 20f * GetSlopeMovementDirection(), ForceMode.Force);

                if (_rb.velocity.y > 0)
                {
                    _rb.AddForce(Vector3.down * 80f, ForceMode.Force);
                }
            }
            else if (_isGrounded)
            {
                _rb.AddForce(_moveSpeed * 10f * _moveDirection.normalized, ForceMode.Force);
            }
            else
            {
                _rb.AddForce(_moveSpeed * 10f * AirDragMultiplier * _moveDirection.normalized, ForceMode.Force);
            }

            // Turn off the gravity if not standing on a slope
            _rb.useGravity = !IsOnSlope();
        }

        private void SpeedControl()
        {
            // If moving on slope, limit velocity
            if (IsOnSlope() && _rb.velocity.magnitude > SpeedLimit)
            {
                _rb.velocity = _rb.velocity.normalized * SpeedLimit;
            }
            else
            {
                var flatVelocity = new Vector3(_rb.velocity.x, 0f, _rb.velocity.z);

                // Limit velocity
                if (flatVelocity.magnitude > SpeedLimit)
                {
                    Vector3 limitedVelocity = flatVelocity.normalized * SpeedLimit;
                    _rb.velocity = new Vector3(limitedVelocity.x, _rb.velocity.y, limitedVelocity.z);
                }
            }

        }

        private void Jump()
        {
            _isExitingSlope = true;

            // Reset Y velocity
            _rb.velocity = new Vector3(_rb.velocity.x, 0f, _rb.velocity.z);

            _rb.AddForce(transform.up * JumpForce, ForceMode.Impulse);
        }

        private void ResetJump()
        {
            _canJump = true;

            _isExitingSlope = false;
        }

        private bool IsOnSlope()
        {
            if (Physics.Raycast(transform.position, Vector3.down, out _slopeHit, PlayerHeight * 0.5f + 0.3f))
            {
                float angle = Vector3.Angle(Vector3.up, _slopeHit.normal);

                return angle < MaxSlopeAngle && angle > -MaxSlopeAngle;
            }

            return false;
        }

        private Vector3 GetSlopeMovementDirection()
        {
            return Vector3.ProjectOnPlane(_moveDirection, _slopeHit.normal).normalized;
        }
    }
}