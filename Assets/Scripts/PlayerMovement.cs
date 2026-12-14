using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    private Vector2 moveInput;
    private Vector2 facingDirection = Vector2.right;
    private bool isDodging = false;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        Move();
        UpdateFacingDirection();
    }

    private void OnMove(InputValue input)
    {
        moveInput = input.Get<Vector2>();
    }

    private void OnDodge(InputValue input)
    {
        if (input.isPressed) // Dodge가 아닐때만
        {
            Dodge();
        }
    }

    private void Dodge()
    {
        isDodging = true;
        // facingDirection으로 이동
        // 무적 메소드 만들어서 호출
    }

    private void Move()
    {
        // dodge 중이 아닐 때만 이동
        rb.linearVelocity = moveInput * moveSpeed;
    }

    private void UpdateFacingDirection()
    {
        if (moveInput != Vector2.zero)
        {
            facingDirection = moveInput.normalized;
        }
    }
}
