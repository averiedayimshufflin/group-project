using UnityEngine;

public class CameraToggle : MonoBehaviour
{
    [Header("Cameras")]
    public Camera mainCamera;
    public Camera cameraTwo;

    private void Start()
    {
        // Ensure one is active at start
        if (mainCamera != null) mainCamera.enabled = true;
        if (cameraTwo != null) cameraTwo.enabled = false;
    }

    private void Update()
    {
        // Toggle on a key press (e.g., Spacebar)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Disable all cameras
            mainCamera.enabled = false;
            cameraTwo.enabled = false;

            // Toggle the active one
            if (mainCamera.enabled)
            {
                cameraTwo.enabled = true;
            }
            else
            {
                mainCamera.enabled = true;
            }
        }
    }
}
