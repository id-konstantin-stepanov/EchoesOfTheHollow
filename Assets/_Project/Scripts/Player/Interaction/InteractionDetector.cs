using UnityEngine;

public class InteractionDetector
{
    private readonly Camera _camera;
    private readonly float _distance;
    private readonly LayerMask _mask;

    public InteractionDetector(Camera camera, float distance, LayerMask mask)
    {
        _camera = camera;
        _distance = distance;
        _mask = mask;
    }

    public IInteractable Detect()
    {
        if (Physics.Raycast(_camera.transform.position, _camera.transform.forward, out RaycastHit hit, _distance, _mask))
        {
            return hit.collider.GetComponentInParent<IInteractable>();
        }
        return null;
    }
}