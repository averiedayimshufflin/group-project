using UnityEngine;


public class PlantWatering : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject PlantReveal;
    [SerializeField] private GameObject PlantRemove;
    [SerializeField] private AudioSource water;

    private bool hasBeenWatered = false;
    
    public void Start()
    {
        PlantReveal.SetActive(false);
        PlantRemove.SetActive(true);
    }

    private void OnTriggerStay(Collider other)
    {
        if (hasBeenWatered)
            return;

        UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable can =
            other.GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        if (can != null && can.isSelected)
        {
            PlantReveal.SetActive(true);
            PlantRemove.SetActive(false);
            hasBeenWatered = true;
            water.Play();
        }
    }
}