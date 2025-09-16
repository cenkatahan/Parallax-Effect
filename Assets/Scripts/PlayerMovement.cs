using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private new Rigidbody2D rigidbody2D;

    private void Update()
    {
        var horizontal = Input.GetAxisRaw("Horizontal");

        rigidbody2D.linearVelocity = new Vector2(horizontal * 5f, transform.position.y);
    }
}
