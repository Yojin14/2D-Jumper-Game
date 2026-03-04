using UnityEngine;

/// <summary>
/// Camera follows the target. Movement direction is UP (Y). Smooth follow with optional dead zone.
/// </summary>
public class CameraController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Follow (direction is UP - Y)")]
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private bool followX = true;
    [SerializeField] private bool followY = true;
    [SerializeField] private float minY = -10f;

    private Vector3 _offset;

    private void Start()
    {
        if (target != null)
            _offset = transform.position - target.position;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = target.position + _offset;
        if (!followX) desired.x = transform.position.x;
        if (!followY) desired.y = transform.position.y;
        desired.y = Mathf.Max(desired.y, minY);
        desired.z = transform.position.z;

        transform.position = Vector3.Lerp(transform.position, desired, smoothSpeed * Time.deltaTime);
    }

    public void SetTarget(Transform t) => target = t;
}
