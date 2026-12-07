using UnityEngine;

public class AmbientLighting : MonoBehaviour
{
    [SerializeField] private Color pastColor;
    [SerializeField] private Color futureColor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RenderSettings.ambientLight = pastColor;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
    }

    // Update is called once per frame
    public void SetAmbientLightingToPast()
    {
        RenderSettings.ambientLight = pastColor;
    }

    public void SetAmbientLightingToFuture()
    {
        RenderSettings.ambientLight = futureColor;
    }
}
