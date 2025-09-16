using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField, Range(0f, 0.9f)] private float parallaxMultiplier;

    private Vector3 _lastCameraPosition;

    private void Start()
    {
        _lastCameraPosition = cameraTransform.position;
    }

    private void LateUpdate()
    {
        var deltaMovement = cameraTransform.position - _lastCameraPosition;
        transform.position += new Vector3(deltaMovement.x * parallaxMultiplier, deltaMovement.y * parallaxMultiplier);
        _lastCameraPosition = cameraTransform.position;
    }
}