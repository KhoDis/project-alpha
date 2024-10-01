using Project;
using UnityEngine;

public class SpringForceHandler : MonoBehaviour
{
    [System.Serializable]
    public struct SpringSettings
    {
        public float Strength;
        public float Damping;
    }

    public SpringSettings PositionSpring = new SpringSettings { Strength = 100f, Damping = 10f };
    public SpringSettings RotationSpring = new SpringSettings { Strength = 100f, Damping = 10f };

    public void ApplyForces(Rigidbody rigidbody, Transform objectGrabPoint, Vector3Int gridPosition)
    {
        Vector3 offset = ((Vector3)gridPosition * Constants.CUBE_SIZE);
        Vector3 rotatedOffset = objectGrabPoint.rotation * offset;

        ApplySpringForce(rigidbody, objectGrabPoint.position, rigidbody.position + rotatedOffset, PositionSpring);
        ApplyTorque(rigidbody, objectGrabPoint.rotation, rigidbody.rotation, RotationSpring);
    }

    private void ApplySpringForce(Rigidbody rigidbody, Vector3 targetPosition, Vector3 currentPosition, SpringSettings settings)
    {
        Vector3 positionDelta = targetPosition - currentPosition;
        Vector3 force = positionDelta * settings.Strength - rigidbody.velocity * settings.Damping;
        rigidbody.AddForce(force, ForceMode.Acceleration);
    }

    private void ApplyTorque(Rigidbody rigidbody, Quaternion targetRotation, Quaternion currentRotation, SpringSettings settings)
    {
        Quaternion deltaRotation = targetRotation * Quaternion.Inverse(currentRotation);
        deltaRotation.ToAngleAxis(out float angle, out Vector3 axis);

        if (angle > 0.1f) // degrees
        {
            Vector3 desiredAngularVelocity = axis * (angle * Mathf.Deg2Rad * settings.Strength);
            Vector3 torque = (desiredAngularVelocity - rigidbody.angularVelocity) * settings.Damping;
            rigidbody.AddTorque(torque, ForceMode.Acceleration);
        }
    }
}
