using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ButtonMaterial : MonoBehaviour
{
    private XRSimpleInteractable interactable;
    private Material material;
    private static readonly int identity = Shader.PropertyToID("_isPressed");
    public bool isOn = false;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        material = GetComponent<Renderer>().material;
    }

    void OnEnable()
    {
        interactable.selectEntered.AddListener(selectEnter);
    }

    void OnDisable()
    {
        interactable.selectEntered.RemoveListener(selectEnter);
    }

    private void selectEnter(SelectEnterEventArgs args) {
        isOn = !isOn;
        material.SetFloat(identity, isOn ? 1f : 0f);
    }
}