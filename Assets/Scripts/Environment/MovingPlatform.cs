
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private float movementDistance = 3f;
    [SerializeField] private float movementSpeed = 1.5f;

    private Rigidbody2D rb;
    private Vector2 startPosition;
    private float elapsedTime;

    public Vector2 PlatformVelocity { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = rb.position;
    }

    private void FixedUpdate()
    {
        elapsedTime += Time.fixedDeltaTime;

        float movement = Mathf.PingPong(
            elapsedTime * movementSpeed,
            movementDistance
        );

        Vector2 targetPosition = startPosition + Vector2.up * movement;

        PlatformVelocity = (targetPosition - rb.position) / Time.fixedDeltaTime;

        rb.MovePosition(targetPosition);
    }
}
