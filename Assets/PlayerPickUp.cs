using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPickUp : MonoBehaviour
{
    public float PickUpDistance = 3f;
    public Transform PlayerCameraTransform; // Raycast origin
    public Transform ObjectGrabPointTransform;
    public LayerMask PickUpLayer;

    [Header("Spring Settings")]
    public float PositionSpringStrength = 100f;
    public float PositionDamping = 10f;
    public float RotationSpringStrength = 100f;
    public float RotationDamping = 10f;

    private GrabbableHandler _grabbableHandler;

    private void Awake()
    {
        // Initialize the GrabbableHandler with parameters
        _grabbableHandler = new GrabbableHandler(PositionSpringStrength, PositionDamping, RotationSpringStrength, RotationDamping);
    }

    private void Update()
    {
        HandlePickUpInput();
    }

    private void FixedUpdate()
    {
        // Apply forces to the grabbed object if any
        if (_grabbableHandler.IsHoldingObject())
        {
            _grabbableHandler.ApplyForces(ObjectGrabPointTransform);
        }
    }

    private void HandlePickUpInput()
    {
        if (Input.GetButtonDown("PickUp"))
        {
            if (!_grabbableHandler.IsHoldingObject())
            {
                TryPickUpObject();
            }
            else
            {
                _grabbableHandler.DropObject();
            }
        }
    }

    private void TryPickUpObject()
    {
        if (Physics.Raycast(PlayerCameraTransform.position, PlayerCameraTransform.forward, out RaycastHit hit, PickUpDistance, PickUpLayer))
        {
            if (hit.transform.TryGetComponent(out ObjectGrabbable grabbable))
            {
                _grabbableHandler.GrabObject(grabbable);
            }
        }
    }
}

public class GrabbableHandler
{
    private ObjectGrabbable _grabbable;
    private Rigidbody _grabbedRigidbody;

    private float _positionSpringStrength;
    private float _positionDamping;
    private float _rotationSpringStrength;
    private float _rotationDamping;

    public GrabbableHandler(float positionSpringStrength, float positionDamping, float rotationSpringStrength, float rotationDamping)
    {
        _positionSpringStrength = positionSpringStrength;
        _positionDamping = positionDamping;
        _rotationSpringStrength = rotationSpringStrength;
        _rotationDamping = rotationDamping;
    }

    public void GrabObject(ObjectGrabbable grabbable)
    {
        _grabbable = grabbable;
        _grabbedRigidbody = grabbable.GetComponent<Rigidbody>();

        // Disable gravity and apply drag for smoother movement
        _grabbedRigidbody.useGravity = false;
        _grabbedRigidbody.drag = 10f;
        _grabbedRigidbody.angularDrag = 5f;

        // Set layer to PickUp Active
        _grabbedRigidbody.gameObject.layer = LayerMask.NameToLayer("PickUp Active");
    }

    public void DropObject()
    {
        if (_grabbedRigidbody == null) return;

        // Re-enable gravity and reset drag
        _grabbedRigidbody.useGravity = true;
        _grabbedRigidbody.drag = 0f;
        _grabbedRigidbody.angularDrag = 0.05f;

        // Set layer to PickUp Passive
        _grabbedRigidbody.gameObject.layer = LayerMask.NameToLayer("PickUp Passive");

        // Clear references
        _grabbable = null;
        _grabbedRigidbody = null;
    }

    public bool IsHoldingObject()
    {
        return _grabbedRigidbody != null;
    }

    public void ApplyForces(Transform objectGrabPoint)
    {
        if (_grabbedRigidbody != null)
        {
            ApplyPositionForce(objectGrabPoint);
            ApplyRotationTorque(objectGrabPoint);
        }
    }

    private void ApplyPositionForce(Transform objectGrabPoint)
    {
        Vector3 targetPosition = objectGrabPoint.position;
        Vector3 positionDelta = targetPosition - _grabbedRigidbody.position;

        // Calculate spring force
        Vector3 force = positionDelta * _positionSpringStrength - _grabbedRigidbody.velocity * _positionDamping;

        // Apply the force
        _grabbedRigidbody.AddForce(force, ForceMode.Acceleration);
    }

    private void ApplyRotationTorque(Transform objectGrabPoint)
    {
        Quaternion targetRotation = objectGrabPoint.rotation;
        Quaternion currentRotation = _grabbedRigidbody.rotation;
        Quaternion deltaRotation = targetRotation * Quaternion.Inverse(currentRotation);

        deltaRotation.ToAngleAxis(out float angleInDegrees, out Vector3 rotationAxis);
        if (angleInDegrees > 0.1f)
        {
            float angleInRadians = angleInDegrees * Mathf.Deg2Rad;
            Vector3 desiredAngularVelocity = rotationAxis * (angleInRadians * _rotationSpringStrength);

            Vector3 angularVelocityDelta = desiredAngularVelocity - _grabbedRigidbody.angularVelocity;
            Vector3 torque = angularVelocityDelta * _rotationDamping;

            _grabbedRigidbody.AddTorque(torque, ForceMode.Acceleration);
        }
    }
}
