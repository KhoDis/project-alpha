using UnityEngine;

[RequireComponent(typeof(GrabbableHandler))]
[RequireComponent(typeof(CubePreviewHandler))]
public class PickUpInputHandler : MonoBehaviour
{
    public float PickUpDistance = 3f;
    public Transform PlayerCameraTransform; // Raycast origin
    public LayerMask PickUpLayer;

    private GrabbableHandler _grabbableHandler;
    private CubePreviewHandler _cubePreviewHandler;

    private void Awake()
    {
        _grabbableHandler = GetComponent<GrabbableHandler>();
        _cubePreviewHandler = GetComponent<CubePreviewHandler>();
    }

    private void Update()
    {
        _cubePreviewHandler.HandlePreview(PlayerCameraTransform, PickUpDistance, PickUpLayer);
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
        if (Physics.Raycast(PlayerCameraTransform.position, PlayerCameraTransform.forward, out RaycastHit hit, PickUpDistance, PickUpLayer))
        {
            if (hit.transform.TryGetComponent(out Grabbable grabbable))
            {
                _grabbableHandler.GrabObject(grabbable);
            }
        }
    }
}
