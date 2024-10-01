using UnityEngine;

public class SpringForceHandler : MonoBehaviour
{
    public float PositionSpringStrength = 100f;
    public float PositionDamping = 10f;
    public float RotationSpringStrength = 100f;
    public float RotationDamping = 10f;

    public void ApplyForces(Rigidbody grabbedRigidbody, Transform objectGrabPoint, Vector3 offset = default)
    {
        ApplyPositionForce(grabbedRigidbody, objectGrabPoint.position, offset);
        ApplyRotationTorque(grabbedRigidbody, objectGrabPoint.rotation);
    }

    private void ApplyPositionForce(Rigidbody grabbedRigidbody, Vector3 targetPosition, Vector3 offset)
    {
        // Draw the point of application of the spring force
        Vector3 origin = grabbedRigidbody.position + offset;
        Debug.DrawLine(grabbedRigidbody.position, targetPosition, Color.red, 0.1f);
        Debug.DrawLine(grabbedRigidbody.position + offset, targetPosition, Color.blue, 0.1f);
        Debug.DrawLine(grabbedRigidbody.position - offset, targetPosition, Color.green, 0.1f);
        //Debug.DrawRay(origin, targetPosition - origin, Color.red, 0.1f);
        Vector3 positionDelta = targetPosition - origin;
        Vector3 force = positionDelta * PositionSpringStrength - grabbedRigidbody.velocity * PositionDamping;
        grabbedRigidbody.AddForce(force, ForceMode.Acceleration);
    }

    private void ApplyRotationTorque(Rigidbody grabbedRigidbody, Quaternion targetRotation)
    {
        Quaternion currentRotation = grabbedRigidbody.rotation;
        Quaternion deltaRotation = targetRotation * Quaternion.Inverse(currentRotation);
        deltaRotation.ToAngleAxis(out float angleInDegrees, out Vector3 rotationAxis);
        if (angleInDegrees > 0.1f)
        {
            float angleInRadians = angleInDegrees * Mathf.Deg2Rad;
            Vector3 desiredAngularVelocity = rotationAxis * (angleInRadians * RotationSpringStrength);
            Vector3 angularVelocityDelta = desiredAngularVelocity - grabbedRigidbody.angularVelocity;
            Vector3 torque = angularVelocityDelta * RotationDamping;
            grabbedRigidbody.AddTorque(torque, ForceMode.Acceleration);
        }
    }
}
