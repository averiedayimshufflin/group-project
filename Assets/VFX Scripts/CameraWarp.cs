using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class CameraWarp : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera vrCamera;
    [SerializeField] private Camera desktopCamera;
    [SerializeField] private Volume warpVolume;
    [SerializeField] private ParticleSystem particlePrefab;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip warpSound;

    [Header("Camera Effect")]
    [SerializeField] private float maxFovIncrease = 20f;
    [SerializeField] private float effectDuration = 1.2f;

    [Header("Color Effect")]
    [SerializeField] private float peakColorWeight = 1f;

    [Header("Particles")]
    [SerializeField] private int particleCount = 12;
    [SerializeField] private float particleDistance = 1f;

    private float originalFov;
    private float originalVolumeWeight;

    private Coroutine warpRoutine;

    private Camera targetCamera;

     private void Awake()
    {
        UpdateActiveCamera();
        if (targetCamera == null)
        {
            enabled = false;
            return;
        }

        if (warpVolume == null)
        {
            enabled = false;
            return;
        }

        originalFov = targetCamera.fieldOfView;
        originalVolumeWeight = warpVolume.weight;

        Debug.Log("CameraWarp initialized on: " + gameObject.name);
    }

    private void UpdateActiveCamera()
    {
        if (vrCamera != null && vrCamera.isActiveAndEnabled)
        {
            targetCamera = vrCamera;
        }
        else if (desktopCamera != null && desktopCamera.isActiveAndEnabled)
        {
            targetCamera = desktopCamera;
        }
        else
        {
            targetCamera = null;
        }
    }

    public void TriggerWarp()
    {
        UpdateActiveCamera();

        if (warpRoutine != null)
            StopCoroutine(warpRoutine);

        warpRoutine = StartCoroutine(Warp());
    }

    private IEnumerator Warp()
    {
        // Play audio
        if (audioSource != null && warpSound != null)
            audioSource.PlayOneShot(warpSound);

        // Spawn particles
        SpawnParticles();

        float elapsed = 0f;

        while (elapsed < effectDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / effectDuration);

            // Smooth pulse: starts at zero, peaks, then returns
            float pulse = Mathf.Sin(t * Mathf.PI);

            // Widen the camera's FOV
            targetCamera.fieldOfView =
                originalFov + maxFovIncrease * pulse;

            // Apply the color grading
            warpVolume.weight = Mathf.Lerp(
                originalVolumeWeight,
                peakColorWeight,
                pulse
            );

            yield return null;
        }

        // Restore original values
        targetCamera.fieldOfView = originalFov;
        warpVolume.weight = originalVolumeWeight;

        warpRoutine = null;
    }

    private void SpawnParticles()
    {
        return;
    }
}
