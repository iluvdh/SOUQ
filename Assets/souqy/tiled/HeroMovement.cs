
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
    [SerializeField] private LayerMask blockingLayer;

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 direction;
    private Vector3 visualStartPosition;
    private float jumpOffset;
    private float verticalSpeed;
    private bool isGrounded = true;

    private RaycastHit2D[] hits = new RaycastHit2D[8];

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (heroVisual != null)
        {
            visualStartPosition = heroVisual.localPosition;
            animator = heroVisual.GetComponent<Animator>();
        }
    }

    private void Update()
    {
        direction = Vector2.zero;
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

        direction = Vector2.ClampMagnitude(direction, 1f);

        // Update character animation.
        UpdateAnimation();

        // Visual jump.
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
            heroVisual.localPosition =
                visualStartPosition + Vector3.up * jumpOffset;
    }

    // Select animation based on movement direction.
    private void UpdateAnimation()
    {
        if (animator == null)
            return;

        int animationDirection = 0;

        if (direction.x > 0)
            animationDirection = 1;
        else if (direction.x < 0)
            animationDirection = 2;
        else if (direction.y > 0)
            animationDirection = 3;
        else if (direction.y < 0)
            animationDirection = 4;

        animator.SetInteger("Direction", animationDirection);
    }

    private void FixedUpdate()
    {
        if (direction == Vector2.zero)
            return;

        float distance = moveSpeed * Time.fixedDeltaTime;

        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(blockingLayer);
        filter.useTriggers = false;

        // Check for solid barriers before moving.
        int count = rb.Cast(
            direction.normalized,
            filter,
            hits,
            distance + 0.01f
        );

        if (count == 0)
        {
            rb.MovePosition(
                rb.position + direction * distance
            );
        }
    }
}
