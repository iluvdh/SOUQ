using UnityEngine;

public class ThiefRun : MonoBehaviour
{
    [SerializeField] private float runSpeed = 2f;
    [SerializeField] private Transform[] waypoints;

    private int currentPoint = -1;

    void Start()
    {
        ChooseNextPoint();
    }

    void Update()
    {
        if (waypoints.Length == 0 || currentPoint == -1)
            return;

        Vector3 target = waypoints[currentPoint].position;
        target.z = transform.position.z;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            runSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target) < 0.05f)
        {
            ChooseNextPoint();
        }
    }

    void ChooseNextPoint()
    {
        if (waypoints.Length == 0)
            return;

        int nextPoint;

        do
        {
            nextPoint = Random.Range(0, waypoints.Length);
        }
        while (nextPoint == currentPoint && waypoints.Length > 1);

        currentPoint = nextPoint;
    }
}