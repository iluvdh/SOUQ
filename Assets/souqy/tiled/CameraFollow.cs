using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform hero;

    private float horizontalOffset;

    private void Start()
    {
        if (hero != null)
        {
            horizontalOffset = transform.position.x - hero.position.x;
        }
    }

    private void LateUpdate()
    {
        if (hero == null)
        {
            return;
        }

        Vector3 position = transform.position;
        position.x = hero.position.x + horizontalOffset;
        transform.position = position;
    }
}