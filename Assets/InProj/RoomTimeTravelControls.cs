using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

public sealed class RoomTimeTravelControls : MonoBehaviour
{
    [SerializeField] private TimeTravel timeTravel;
    [SerializeField] private GameObject xrRig;
    [SerializeField] private Camera pastPreview;
    [SerializeField] private Camera futurePreview;

    private InputAction travelAction;
    private bool usingVr;

    private void Awake()
    {
        travelAction = new InputAction("Switch time period", InputActionType.Button, "<Keyboard>/t");
        travelAction.AddBinding("<XRController>{RightHand}/{SecondaryButton}");
        travelAction.AddBinding("<XRController>{RightHand}/secondaryButton");
    }

    private void OnEnable()
    {
        travelAction.performed += SwitchPeriod;
        travelAction.Enable();
    }

    private void Start()
    {
        var displays = new List<XRDisplaySubsystem>();
        SubsystemManager.GetSubsystems(displays);
        usingVr = displays.Exists(display => display.running);

        if (usingVr)
        {
            SetPreview(pastPreview, false);
            SetPreview(futurePreview, false);
            xrRig.SetActive(true);
        }
        else
        {
            ShowCurrentPreview();
        }
    }

    private void SwitchPeriod(InputAction.CallbackContext context)
    {
        if (timeTravel.IsInFuture)
            timeTravel.TravelToPast();
        else
            timeTravel.TravelToFuture();

        if (!usingVr)
            ShowCurrentPreview();
    }

    private void ShowCurrentPreview()
    {
        var current = timeTravel.IsInFuture ? futurePreview : pastPreview;
        var previous = timeTravel.IsInFuture ? pastPreview : futurePreview;
        SetPreview(previous, false);
        SetPreview(current, true);
    }

    private static void SetPreview(Camera camera, bool active)
    {
        camera.enabled = active;
        if (camera.TryGetComponent<AudioListener>(out var listener))
            listener.enabled = active;
    }

    private void OnDisable()
    {
        travelAction.Disable();
        travelAction.performed -= SwitchPeriod;
    }

    private void OnDestroy()
    {
        travelAction?.Dispose();
    }
}
