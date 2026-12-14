using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class TimeTravel : MonoBehaviour
{
    [SerializeField] private XROrigin xrOrigin;
    [SerializeField] private Transform teleportTarget;
    [SerializeField] private Volume futureVolume;
    [SerializeField] private Volume pastVolume;

    [SerializeField] private AudioSource audioSource;

    [SerializeField] private CameraWarp cameraWarp;

    [SerializeField] private AudioSource BGMusic;
    public CharacterController PCPlayer;
    public Rigidbody key;
    private bool keyTeleport = false;
    public bool IsInFuture;
    private Vector3 targetPos;
    public GameObject pastTM;
    public GameObject futureTM;
    private XRSimpleInteractable pastInteractable;
    private XRSimpleInteractable futureInteractable;
    public void Awake()
    {
        pastInteractable = pastTM.GetComponent<XRSimpleInteractable>();
        futureInteractable = futureTM.GetComponent<XRSimpleInteractable>();
        pastInteractable.selectEntered.AddListener(OnTravelToFuture);
        futureInteractable.selectEntered.AddListener(OnTravelToPast);
        IsInFuture = false;
    }

    public void OnTravelToPast(SelectEnterEventArgs args) {
        TravelToPast();
    }
    public void TravelToPast()
    {
        targetPos = PCPlayer.transform.position;
        targetPos.x = targetPos.x - 28.71f;
        teleportTarget.position = targetPos;
        xrOrigin.MoveCameraToWorldLocation(teleportTarget.position); 
        PCPlayer.enabled = false;
        PCPlayer.transform.position = teleportTarget.position;
        PCPlayer.enabled = true;
        cameraWarp.TriggerWarp();
        BGMusic.volume = 0.34f;
        BGMusic.pitch = 1f;
        IsInFuture = false;
        futureVolume.weight = 0f;
        pastVolume.weight = 1f;
    }

    public void OnTravelToFuture(SelectEnterEventArgs args) {
        TravelToFuture();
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
        cameraWarp.TriggerWarp();
        BGMusic.volume = 0.15f;
        BGMusic.pitch = 0.9f;
        futureVolume.weight = 1f;
        pastVolume.weight = 0f;

        keyTeleport = true;
        IsInFuture = true;
    }

    void FixedUpdate()
    {
        key.isKinematic = !(CandleLit.isLit);

        if (keyTeleport)
        {
            key.isKinematic = true;
            var keyCollider = key.GetComponent<Collider>();
            keyCollider.enabled = false;
            key.transform.position = new Vector3(23f, 3.6f, 1.235f);
            key.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
            keyCollider.enabled = true;
            keyTeleport = false;
        }

    }
}
