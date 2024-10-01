using Project.Contraption;
using UnityEngine;

public class CubePreviewHandler : MonoBehaviour
{
    public GameObject CubePreviewPrefab;
    public float CubeSize = 1f;

    private GameObject _currentCubePreview = null;
    private Cube _currentCore = null;

    public void HandlePreview(Transform playerCamera, float pickUpDistance, LayerMask pickUpLayer)
    {
        // If the raycast hits nothing, disable the cube preview
        if (!Physics.Raycast(playerCamera.position, playerCamera.forward, out RaycastHit hit, pickUpDistance, pickUpLayer))
        {
            DisableCube();
            return;
        }

        if (!hit.transform.TryGetComponent(out Cube core))
        {
            DisableCube();
            return;
        }

        if (_currentCore != core)
        {
            if (_currentCubePreview != null)
            {
                Destroy(_currentCubePreview);
            }

            _currentCubePreview = Instantiate(CubePreviewPrefab);
            _currentCubePreview.transform.localScale = Vector3.one * CubeSize;
            _currentCore = core;
        }

        Vector3 position = hit.transform.position + hit.normal * CubeSize;
        Quaternion rotation = hit.transform.rotation;
        _currentCubePreview.transform.SetPositionAndRotation(position, rotation);
        _currentCubePreview.SetActive(true);
    }

    private void DisableCube()
    {
        if (_currentCubePreview != null)
        {
            _currentCubePreview.SetActive(false);
        }
        _currentCore = null;
    }
}
