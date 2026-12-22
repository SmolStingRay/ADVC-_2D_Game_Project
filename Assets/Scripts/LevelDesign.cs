
using UnityEngine;

public class LevelDesign : MonoBehaviour
{
    [Header("Player Detection")]
    public string playerTag = "Player";

    [Header("Camera Background")]
    public Color backgroundColour = Color.black;
    public Camera targetCamera;

    [Header("Player Appearance")]
    public SpriteRenderer playerSpriteRenderer;
    public Sprite newPlayerSprite;

    private void Start()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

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
        Rigidbody2D rb = collision.attachedRigidbody;

        GameObject player = rb != null
            ? rb.gameObject
            : collision.gameObject;

        if (!player.CompareTag(playerTag) &&
            !collision.CompareTag(playerTag))
        {
            return;
        }

        // Change camera background
        if (targetCamera != null)
        {
            targetCamera.backgroundColor = backgroundColour;
        }

        // Find the player's SpriteRenderer if not manually assigned
        if (playerSpriteRenderer == null)
        {
            playerSpriteRenderer =
                player.GetComponentInChildren<SpriteRenderer>();
        }

        // Change player sprite
        if (playerSpriteRenderer != null)
        {
            if (newPlayerSprite != null)
            {
                playerSpriteRenderer.sprite = newPlayerSprite;

                Debug.Log("Player sprite successfully changed!");
            }
            else
            {
                Debug.LogWarning("No replacement sprite assigned!");
            }
        }
        else
        {
            Debug.LogWarning("Could not find the player's SpriteRenderer!");
        }
    }
}
