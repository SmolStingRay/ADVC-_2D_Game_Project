
using UnityEngine;

public class Waypoints : MonoBehaviour
{
    [Header("Player Detection")]
    public string playerTag = "Player";

    [Header("Teleport Destination")]
    public Vector3 destinationPosition = new Vector3(0f, 0f, 0f);

    [Header("Teleport Settings")]
    public bool resetVelocity = true;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        CheckPlayer(collision);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckPlayer(collision.collider);
    }

    private void CheckPlayer(Collider2D collision)
    {
        // Find the main player object
        Rigidbody2D rb = collision.attachedRigidbody;

        GameObject player = rb != null
            ? rb.gameObject
            : collision.gameObject;

        // Check player identity
        if (!player.CompareTag(playerTag) &&
            !collision.CompareTag(playerTag))
        {
            return;
        }

        // Teleport player
        player.transform.position = destinationPosition;

        // Reset movement velocity if enabled
        if (rb != null && resetVelocity)
        {
            rb.linearVelocity = Vector2.zero;
        }

        Debug.Log("PLAYER TELEPORTED TO: " + destinationPosition);
    }
}
