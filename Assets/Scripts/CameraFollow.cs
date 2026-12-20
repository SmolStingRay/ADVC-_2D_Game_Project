
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Camera Settings")]
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    [Header("Camera Zoom")]
    public float zoomLevel = 5f;
    public float minZoom = 2f;
    public float maxZoom = 12f;
    public float zoomSpeed = 2f;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();

        cam.orthographic = true;
        cam.orthographicSize = zoomLevel;
    }

    void LateUpdate()
    {
        if (player == null)
            return;

        // Camera follows player
        Vector3 targetPosition = player.position + offset;

        Vector3 smoothPosition = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );

        transform.position = smoothPosition;

        // Smoothly adjust camera zoom
        cam.orthographicSize = Mathf.Lerp(
            cam.orthographicSize,
            zoomLevel,
            zoomSpeed * Time.deltaTime
        );

        // Keep zoom within allowed limits
        zoomLevel = Mathf.Clamp(zoomLevel, minZoom, maxZoom);
    }
}
