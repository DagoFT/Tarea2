using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyDormido : MonoBehaviour
{
    public Transform player;
    public float wakeRadius = 12f;
    public float chaseSpeed = 2.5f;
    public float sleepRotateSpeed = 30f;

    private Rigidbody rb;
    private bool awake = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= wakeRadius)
            awake = true;

        if (awake)
        {
            Vector3 target = new Vector3(
                player.position.x,
                transform.position.y,
                player.position.z
            );

            rb.MovePosition(
                Vector3.MoveTowards(
                    rb.position,
                    target,
                    chaseSpeed * Time.fixedDeltaTime
                )
            );

            transform.LookAt(target);
        }
        else
        {
            transform.Rotate(0f, sleepRotateSpeed * Time.fixedDeltaTime, 0f);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameManager.Instance.GameOver();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, wakeRadius);
    }
}