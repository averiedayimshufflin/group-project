using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class CandleLit : MonoBehaviour
{
    public GameObject candleFuture;
    public GameObject candleWaxFuture;
    public GameObject fire;
    public bool isLit = false;
    private XRSimpleInteractable simpleInteractable;


    private void Start()
    {
        simpleInteractable = GetComponent<XRSimpleInteractable>();
        simpleInteractable.selectEntered.AddListener(OnGrab);
        candleFuture.SetActive(true);
        candleWaxFuture.SetActive(false);
        fire.SetActive(false);
    }
    private void OnGrab(SelectEnterEventArgs args)
    {
        SetLit();
    }

    private void SetLit()
    {
        isLit = !isLit;
        candleFuture.SetActive(!isLit);
        candleWaxFuture.SetActive(isLit);
        fire.SetActive(isLit);
    }
}
