using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class CandleLit : MonoBehaviour
{
    public GameObject candleFuture;
    public GameObject candleWaxFuture;
    public GameObject fire;
    [SerializeField]
    public static bool isLit = true;
    private XRSimpleInteractable simpleInteractable;


    void Start()
    {
        isLit = true;
        simpleInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
        simpleInteractable.activated.AddListener(OnGrab);
        OnGrab(null);
    }

    private void OnGrab(ActivateEventArgs args)
    {
        isLit = !isLit;
        candleFuture.SetActive(!isLit);
        candleWaxFuture.SetActive(isLit);
        fire.SetActive(isLit);
    }
}