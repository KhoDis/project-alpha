using Project.Contraption;
using UnityEngine;

[RequireComponent(typeof(GrabbableHandler))]
[RequireComponent(typeof(CubePreviewHandler))]
public class PickUpInputHandler : MonoBehaviour
{
    public float PickUpDistance = 3f;
    public Transform PlayerCameraTransform; // Raycast origin
    public LayerMask RaycastLayer; // Everything except the player

    private GrabbableHandler _grabbableHandler;
    private CubePreviewHandler _cubePreviewHandler;

    private void Awake()
    {
        _grabbableHandler = GetComponent<GrabbableHandler>();
        _cubePreviewHandler = GetComponent<CubePreviewHandler>();
    }

    private void Update()
    {
        // Preview the attachment
        if (_grabbableHandler.IsHoldingObject())
        {
            _cubePreviewHandler.HandlePreview(PlayerCameraTransform, PickUpDistance, RaycastLayer);
        }

        HandlePickUpInput();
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
        // Shoot a raycast
        if (!Physics.Raycast(
                PlayerCameraTransform.position,
                PlayerCameraTransform.forward,
                out RaycastHit hit,
                PickUpDistance,
                RaycastLayer
            )) return;

        // Extract components
        if (!hit.collider.TryGetComponent(out Cube cube)) return;
        if (!hit.transform.TryGetComponent(out Contraption contraption)) return;

        // Grab the cube
        _grabbableHandler.GrabObject(contraption, cube.GridPosition);
    }
}
