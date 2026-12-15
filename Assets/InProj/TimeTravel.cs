using UnityEngine;
using UnityEngine.Rendering;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class TimeTravel : MonoBehaviour
{
    [SerializeField] private XROrigin xrOrigin;
    [SerializeField] private Transform teleportTarget;
    [SerializeField] private Volume pastVolume;
    [SerializeField] private Volume futureVolume;
    [SerializeField] private CameraWarp cameraWarp;

    [SerializeField] private AudioSource audioSource;

    [SerializeField] private AudioSource BGMusic;
    public CandleLit candle;
    public CharacterController PCPlayer;
    public Rigidbody key;
    private bool keyTeleport = false;
    private Vector3 targetPos;
    public GameObject pastTM;
    public GameObject futureTM;
    private XRSimpleInteractable pastInteractable;
    private XRSimpleInteractable futureInteractable;

    public bool IsInFuture { get; private set; }

    public void Awake()
    {
        pastInteractable = pastTM.GetComponent<XRSimpleInteractable>();
        futureInteractable = futureTM.GetComponent<XRSimpleInteractable>();
        pastInteractable.selectEntered.AddListener(OnPastMachineSelected);
        futureInteractable.selectEntered.AddListener(OnFutureMachineSelected);
    }

    private void OnPastMachineSelected(SelectEnterEventArgs args) => TravelToFuture();
    private void OnFutureMachineSelected(SelectEnterEventArgs args) => TravelToPast();

    public void TravelToPast()
    {
        targetPos = PCPlayer.transform.position;
        targetPos.x = targetPos.x - 28.71f;
        teleportTarget.position = targetPos;
        xrOrigin.MoveCameraToWorldLocation(teleportTarget.position); 
        PCPlayer.enabled = false;
        PCPlayer.transform.position = teleportTarget.position;
        PCPlayer.enabled = true;
        IsInFuture = false;
        audioSource.Play();
        BGMusic.volume = 0.34f;
        BGMusic.pitch = 1f;
        UpdateTravelEffects();
    }

    public void TravelToFuture()
    {
        targetPos = PCPlayer.transform.position;
        targetPos.x = targetPos.x + 28.71f;
        teleportTarget.position = targetPos;
        xrOrigin.MoveCameraToWorldLocation(teleportTarget.position);
        PCPlayer.enabled = false;
        PCPlayer.transform.position = teleportTarget.position;
        PCPlayer.enabled = true;
        IsInFuture = true;
        audioSource.Play();
        BGMusic.volume = 0.15f;
        BGMusic.pitch = 0.9f;

        keyTeleport = true;
        UpdateTravelEffects();
    }

    private void UpdateTravelEffects()
    {
        if (pastVolume != null)
            pastVolume.weight = IsInFuture ? 0f : 1f;
        if (futureVolume != null)
            futureVolume.weight = IsInFuture ? 1f : 0f;
        if (cameraWarp != null)
            cameraWarp.TriggerWarp();
    }

    void FixedUpdate()
    {
        key.isKinematic = !candle.isLit;

        if (keyTeleport)
        {
            key.isKinematic = true;
            var keyCollider = key.GetComponent<Collider>();
            keyCollider.enabled = false;
            if (candle.isLit) {key.transform.position = new Vector3(23.31f, 3.74f, 1.215f);}
            else {key.transform.position = new Vector3(10f, 4f, -2.1f);}
            key.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
            keyCollider.enabled = true;
            keyTeleport = false;
        }

    }
}
