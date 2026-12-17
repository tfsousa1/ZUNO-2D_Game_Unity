
using UnityEngine;

[DefaultExecutionOrder(100)]
public class MovingPlatformRider : MonoBehaviour
{
    private Rigidbody2D rb;
    private MovingPlatform currentPlatform;
    private bool standingOnPlatform;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (currentPlatform == null || !standingOnPlatform)
            return;

        if (rb.linearVelocity.y > 0.1f)
            return;

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            currentPlatform.PlatformVelocity.y
        );
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        MovingPlatform platform =
            collision.gameObject.GetComponent<MovingPlatform>();

        if (platform == null)
            return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                currentPlatform = platform;
                standingOnPlatform = true;
                return;
            }
        }

        standingOnPlatform = false;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        MovingPlatform platform =
            collision.gameObject.GetComponent<MovingPlatform>();

        if (platform != null && platform == currentPlatform)
        {
            currentPlatform = null;
            standingOnPlatform = false;
        }
    }
}
