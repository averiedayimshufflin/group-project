using UnityEngine;

public class HoverOutline : MonoBehaviour
{

    [SerializeField] private Behaviour outline;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void showOutline()
    {
        outline.enabled = true;
    }

    public void hideOutline()
    {
        outline.enabled = false;
    }
}
