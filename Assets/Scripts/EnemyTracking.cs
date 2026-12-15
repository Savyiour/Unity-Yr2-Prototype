using UnityEngine;

public class EnemyTracking : MonoBehaviour
{
    public Transform target;
    public float moveSpeed = 2f;

    void Update()
    {
        if (target == null) return;

        transform.position = Vector2.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
    }
}
