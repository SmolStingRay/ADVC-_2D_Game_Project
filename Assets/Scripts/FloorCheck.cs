
using UnityEngine;

public class FloorCheck : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check whether the object touching this floor is the player
        PlayerJump playerJump = collision.gameObject.GetComponent<PlayerJump>();

        if (playerJump != null)
        {
            // Replenish the player's jump resources
            playerJump.ReplenishJumps();
        }
    }
}
