
using UnityEngine;
using Unity.VisualScripting;

public class ThiefRun : MonoBehaviour
{
    [SerializeField] private float runSpeed = 0.8f;
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private GameObject woman;
    [SerializeField] private LayerMask blockingLayer;

    private Animator animator;
    private Collider2D thiefCollider;
    private int currentPoint = 0;
    private bool hasStolen = false;

    private RaycastHit2D[] hits = new RaycastHit2D[8];

    void Awake()
    {
        animator = GetComponent<Animator>();
        thiefCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
if(Time.timeScale==0f) return;
        if (waypoints == null || waypoints.Length == 0)
            return;

        Vector3 target = waypoints[currentPoint].position;
        target.z = transform.position.z;

        Vector3 direction = target - transform.position;

        float distance = Mathf.Min(
            runSpeed * Time.deltaTime,
            direction.magnitude
        );

        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(blockingLayer);
        filter.useTriggers = false;

        // Check for obstacles.
        if (thiefCollider != null && distance > 0)
        {
            int count = thiefCollider.Cast(
                direction.normalized,
                filter,
                hits,
                distance + 0.01f
            );

            if (count > 0)
            {
                if (animator != null)
                    animator.SetInteger("Direction", 0);

                return;
            }
        }

        // Update animation direction.
        if (animator != null)
        {
            int animationDirection = 0;

            if (direction.sqrMagnitude > 0.0025f)
            {
                if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
                    animationDirection = direction.x > 0 ? 1 : 2;
                else
                    animationDirection = direction.y > 0 ? 3 : 4;
            }

            animator.SetInteger("Direction", animationDirection);
        }

        // Move towards the waypoint.
        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            distance
        );

        if (Vector3.Distance(transform.position, target) < 0.05f)
        {
            // Steal the niqab once.
            if (currentPoint == 0 && !hasStolen && woman != null)
            {
                CustomEvent.Trigger(woman, "NiqabStolen");
                hasStolen = true;
            }

            currentPoint = (currentPoint + 1) % waypoints.Length;
        }
    }
}
