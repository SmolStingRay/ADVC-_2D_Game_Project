
using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [Header("Jump Settings")]
    public float jumpForce = 10f;
    public int maxJumps = 2;

    [Header("Jump Resources")]
    public int jumpsRemaining = 2;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        jumpsRemaining = maxJumps;
    }

    void Update()
    {
        // Check for jump input
        if (Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.W) ||
            Input.GetKeyDown(KeyCode.UpArrow))
        {
            Jump();
        }
    }

    public void Jump()
    {
        // Prevent jumping if no jumps remain
        if (jumpsRemaining <= 0)
            return;

        // Reset vertical velocity before jumping
        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x, 0f);

        // Apply jump force
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        // Consume one jump
        jumpsRemaining--;

        Debug.Log("Jumps remaining: " + jumpsRemaining);
    }

    public void ReplenishJumps()
    {
        jumpsRemaining = maxJumps;

        Debug.Log("Jumps replenished: " + jumpsRemaining);
    }
}
