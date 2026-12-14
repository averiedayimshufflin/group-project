using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class CameraWarp : MonoBehaviour
{
    [SerializeField] private Camera vrCamera;
    [SerializeField] private Camera desktopCamera;
    [SerializeField] private Volume warpVolume;
    [SerializeField] private float maxFovIncrease = 20f;
    [SerializeField, Min(0.01f)] private float effectDuration = 1.2f;
    [SerializeField, Range(0f, 1f)] private float peakColorWeight = 1f;

    private Coroutine warpRoutine;
    private Camera fovCamera;
    private float originalFov;
    private float originalVolumeWeight;

    public void TriggerWarp()
    {
        if (!isActiveAndEnabled || warpVolume == null || effectDuration <= 0f)
            return;

        StopWarp();

        var activeCamera = vrCamera != null && vrCamera.isActiveAndEnabled ? vrCamera : desktopCamera;
        if (activeCamera != null && activeCamera.isActiveAndEnabled &&
            !activeCamera.stereoEnabled && !activeCamera.orthographic)
        {
            fovCamera = activeCamera;
            originalFov = activeCamera.fieldOfView;
        }

        originalVolumeWeight = warpVolume.weight;
        warpRoutine = StartCoroutine(Warp());
    }

    private IEnumerator Warp()
    {
        float elapsed = 0f;
        while (elapsed < effectDuration)
        {
            float pulse = Mathf.Sin(Mathf.PI * elapsed / effectDuration);
            if (fovCamera != null)
                fovCamera.fieldOfView = originalFov + maxFovIncrease * pulse;
            warpVolume.weight = Mathf.Lerp(originalVolumeWeight, peakColorWeight, pulse);

            yield return null;
            elapsed += Time.unscaledDeltaTime;
        }

        RestoreVisuals();
        warpRoutine = null;
    }

    private void OnDisable() => StopWarp();

    private void StopWarp()
    {
        if (warpRoutine == null)
            return;

        StopCoroutine(warpRoutine);
        RestoreVisuals();
        warpRoutine = null;
    }

    private void RestoreVisuals()
    {
        if (fovCamera != null)
            fovCamera.fieldOfView = originalFov;
        if (warpVolume != null)
            warpVolume.weight = originalVolumeWeight;
        fovCamera = null;
    }
}
