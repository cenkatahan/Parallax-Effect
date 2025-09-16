using UnityEngine;

public class InfiniteParallaxEffect : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField, Range(0f, .9f)] private float parallaxMultiplier;

    private float _spriteWidth;
    private float _startPosition;
    // private Vector3 _lastCameraPosition;

    private void Start()
    {
        _startPosition = transform.position.x;
        // _lastCameraPosition = cameraTransform.position;
        _spriteWidth = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    private void LateUpdate()
    {
        MoveInfiniteParallax();
    }

    private void MoveInfiniteParallax()
    {
        var distance = cameraTransform.position.x * parallaxMultiplier;
        var movement = cameraTransform.position.x * (1 - parallaxMultiplier);

        transform.position = new Vector3(_startPosition + distance, transform.position.y, transform.position.z);

        // if bg has reached the end of its length, adjust its position for infinite scrolling.
        if (movement > _startPosition + _spriteWidth)
        {
            _startPosition += _spriteWidth;
        }
        else if (movement < _startPosition - _spriteWidth)
        {
            _startPosition -= _spriteWidth;
        }
    }


    // private void MoveParallaxBackground()
    // {
    //     var deltaMovement = cameraTransform.position - _lastCameraPosition;
    //     transform.position += new Vector3(deltaMovement.x * parallaxMultiplier, 0);
    //     _lastCameraPosition = cameraTransform.position;
    //
    //     // Check if the background needs to be tiled
    //     if (cameraTransform.position.x > transform.position.x + _spriteWidth)
    //     {
    //         transform.position = new Vector3(transform.position.x + _spriteWidth, transform.position.y,
    //             transform.position.z);
    //     }
    //     else if (cameraTransform.position.x < transform.position.x - _spriteWidth)
    //     {
    //         transform.position = new Vector3(transform.position.x - _spriteWidth, transform.position.y,
    //             transform.position.z);
    //     }
    // }
}