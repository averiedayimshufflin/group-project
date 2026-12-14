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


    private void Start()
    {
        if (!TryGetComponent(out simpleInteractable) ||
            candleFuture == null || candleWaxFuture == null || fire == null)
            return;

        simpleInteractable.activated.AddListener(OnGrab);
        SetLit(false);
    }

    private void OnDestroy()
    {
        if (simpleInteractable != null)
            simpleInteractable.activated.RemoveListener(OnGrab);
    }

    private void OnGrab(ActivateEventArgs args)
    {
        SetLit(!isLit);
    }

    private void SetLit(bool lit)
    {
        isLit = lit;
        candleFuture.SetActive(!isLit);
        candleWaxFuture.SetActive(isLit);
        fire.SetActive(isLit);
    }
}
