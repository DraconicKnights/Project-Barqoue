using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private float smoothSpeed = 0.125f;

    private Transform _playerTransform;

    private void Awake()
    {
        _playerTransform = GetComponentInParent<Transform>();
    }

    private void FixedUpdate()
    {
        Vector3 targetPosition = _playerTransform.position;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, targetPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}
