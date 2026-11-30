
using UnityEngine;

public class ThiefRun : MonoBehaviour
{
    [SerializeField] private float runSpeed = 2f;
    [SerializeField] private Transform[] waypoints;

    private int currentPoint = 0;

    void Update()
    {
        if (waypoints == null || waypoints.Length == 0)
            return;

        Vector3 target = waypoints[currentPoint].position;
        target.z = transform.position.z;

        // Move towards the current waypoint.
        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            runSpeed * Time.deltaTime
        );

        // Move to the next waypoint in order.
        if (Vector3.Distance(transform.position, target) < 0.05f)
        {
            currentPoint = (currentPoint + 1) % waypoints.Length;
        }
    }
}
