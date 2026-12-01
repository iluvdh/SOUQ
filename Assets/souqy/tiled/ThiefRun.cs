
using UnityEngine;

public class ThiefRun : MonoBehaviour
{
    [SerializeField] private float runSpeed = 2f;
    [SerializeField] private Transform[] waypoints;

    private Animator animator;
    private int currentPoint = 0;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (waypoints == null || waypoints.Length == 0)
            return;

        Vector3 target = waypoints[currentPoint].position;
        target.z = transform.position.z;

        Vector3 direction = target - transform.position;

        // Update running animation.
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

        // Move towards the current waypoint.
        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            runSpeed * Time.deltaTime
        );

        // Move to the next waypoint.
        if (Vector3.Distance(transform.position, target) < 0.05f)
        {
            currentPoint = (currentPoint + 1) % waypoints.Length;
        }
    }
}
