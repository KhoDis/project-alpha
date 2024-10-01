using Project;
using UnityEngine;

[RequireComponent(typeof(SpringForceHandler))]
public class GrabbableHandler : MonoBehaviour
{
    public Transform ObjectGrabTargetTransform;

    private IGrabbable _grabbable;
    private Vector3Int _cubeGridPosition = Vector3Int.zero;
    private Rigidbody _grabbedRigidbody;
    private SpringForceHandler _springForceHandler;

    private void Awake()
    {
        _springForceHandler = GetComponent<SpringForceHandler>();
    }

    public void GrabObject(IGrabbable grabbable, Vector3Int cubeGridPosition)
    {
        _grabbable = grabbable;
        _grabbedRigidbody = grabbable.GetRigidbody();
        _cubeGridPosition = cubeGridPosition;

        _grabbedRigidbody.useGravity = false;
        _grabbedRigidbody.drag = 10f;
        _grabbedRigidbody.angularDrag = 5f;
        _grabbedRigidbody.gameObject.layer = LayerMask.NameToLayer("PickUp Active");
    }

    public void DropObject()
    {
        if (_grabbedRigidbody == null) return;

        _grabbedRigidbody.useGravity = true;
        _grabbedRigidbody.drag = 0f;
        _grabbedRigidbody.angularDrag = 0.05f;
        _grabbedRigidbody.gameObject.layer = LayerMask.NameToLayer("PickUp Passive");

        _grabbable = null;
        _grabbedRigidbody = null;
        _cubeGridPosition = Vector3Int.zero;
    }

    public bool IsHoldingObject()
    {
        return _grabbedRigidbody != null;
    }

    private void FixedUpdate()
    {
        if (IsHoldingObject())
        {
            Vector3 offset = ((Vector3)_cubeGridPosition * Constants.CUBE_SIZE);
            Vector3 rotatedOffset = ObjectGrabTargetTransform.rotation * offset;

            _springForceHandler.ApplyForces(_grabbedRigidbody, ObjectGrabTargetTransform, rotatedOffset);
        }
    }
}
