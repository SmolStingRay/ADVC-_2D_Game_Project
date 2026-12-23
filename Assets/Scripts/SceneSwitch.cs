
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitch : MonoBehaviour
{
    [Header("Scene Settings")]
    public int sceneToLoad = 1;

    [Header("Switch Methods")]
    public bool switchOnClick = true;
    public bool switchOnContact = false;

    [Header("Contact Settings")]
    public string playerTag = "Player";

    private bool sceneSwitching = false;

    private void OnMouseDown()
    {
        if (switchOnClick)
            SwitchScene();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (switchOnContact && IsValidContact(collision.gameObject))
            SwitchScene();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (switchOnContact && IsValidContact(collision.gameObject))
            SwitchScene();
    }

    private bool IsValidContact(GameObject other)
    {
        if (string.IsNullOrWhiteSpace(playerTag))
            return true;

        return other.CompareTag(playerTag);
    }

    private void SwitchScene()
    {
        if (sceneSwitching)
            return;

        if (sceneToLoad < 0 ||
            sceneToLoad >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError("SceneSwitch: Invalid scene build index: " + sceneToLoad);
            return;
        }

        sceneSwitching = true;

        Debug.Log("SceneSwitch: Loading scene index " + sceneToLoad);

        SceneManager.LoadScene(sceneToLoad);
    }
}
