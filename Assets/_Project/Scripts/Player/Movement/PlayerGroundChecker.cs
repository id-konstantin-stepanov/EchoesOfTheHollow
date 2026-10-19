using UnityEngine;

public class PlayerGroundChecker : MonoBehaviour
{
    [Header("Ground Check")]
    [SerializeField] private Transform _groundPoint;
    [SerializeField] private float _radius = 0.2f;
    [SerializeField] private LayerMask _groundMask;

    public bool IsGrounded => Physics.CheckSphere(_groundPoint.position, _radius, _groundMask);

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (_groundPoint == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(_groundPoint.position, _radius);
    }
#endif
}