using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Plant : MonoBehaviour
{
    public GameObject leaves;
    private XRSimpleInteractable interactable;
    public bool isOn = false;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        interactable.selectEntered.AddListener(selectEnter);
    }

    private void selectEnter(SelectEnterEventArgs args) {
        leaves.SetActive(true);
    }
}