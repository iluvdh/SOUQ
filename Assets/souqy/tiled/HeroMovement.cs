using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class HeroMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float jumpHeight = 0.8f;
    [SerializeField] private float gravity = 12f;
    [SerializeField] private Transform heroVisual;

    private Vector3 visualStartPosition;
    private float jumpOffset;
    private float verticalSpeed;
    private bool isGrounded = true;

    private void Awake()
    {
        if (heroVisual != null)
            visualStartPosition = heroVisual.localPosition;
    }

    private void Update()
    {
        Vector2 direction = Vector2.zero;
        bool jumpPressed = false;

#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;

        if (keyboard != null)
        {
            if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed)
                direction.x -= 1f;

            if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed)
                direction.x += 1f;

            if (keyboard.upArrowKey.isPressed || keyboard.wKey.isPressed)
                direction.y += 1f;

            if (keyboard.downArrowKey.isPressed || keyboard.sKey.isPressed)
                direction.y -= 1f;

            jumpPressed = keyboard.spaceKey.wasPressedThisFrame;
        }
#else
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            direction.x -= 1f;

        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            direction.x += 1f;

        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
            direction.y += 1f;

        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
            direction.y -= 1f;

        jumpPressed = Input.GetKeyDown(KeyCode.Space);
#endif

        // Keep diagonal and straight movement at the same speed.
        direction = Vector2.ClampMagnitude(direction, 1f);
        Vector3 movement = new Vector3(direction.x, direction.y, 0f);
        transform.position += movement * (moveSpeed * Time.deltaTime);

        if (jumpPressed && isGrounded)
        {
            verticalSpeed = Mathf.Sqrt(2f * gravity * jumpHeight);
            isGrounded = false;
        }

        if (!isGrounded)
        {
            jumpOffset += verticalSpeed * Time.deltaTime;
            verticalSpeed -= gravity * Time.deltaTime;

            if (jumpOffset <= 0f)
            {
                jumpOffset = 0f;
                verticalSpeed = 0f;
                isGrounded = true;
            }
        }

        if (heroVisual != null)
            heroVisual.localPosition = visualStartPosition + Vector3.up * jumpOffset;
    }
}