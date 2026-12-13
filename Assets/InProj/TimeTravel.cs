using UnityEngine;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class TimeTravel : MonoBehaviour
{
    [SerializeField] private XROrigin xrOrigin;
    [SerializeField] private Transform teleportTarget;

    [SerializeField] private AudioSource audioSource;

    [SerializeField] private AudioSource BGMusic;
    public CharacterController PCPlayer;
    public Rigidbody key;
    private bool keyTeleport = false;
    private Vector3 targetPos;
    public GameObject pastTM;
    public GameObject futureTM;
    private XRSimpleInteractable pastInteractable;
    private XRSimpleInteractable futureInteractable;
    public void Awake()
    {
        pastInteractable = pastTM.GetComponent<XRSimpleInteractable>();
        futureInteractable = futureTM.GetComponent<XRSimpleInteractable>();
        pastInteractable.selectEntered.AddListener(TravelToFuture);
        futureInteractable.selectEntered.AddListener(TravelToPast);
    }
    private void TravelToPast(SelectEnterEventArgs args)
    {
        targetPos = PCPlayer.transform.position;
        targetPos.x = targetPos.x - 28.71f;
        teleportTarget.position = targetPos;
        xrOrigin.MoveCameraToWorldLocation(teleportTarget.position); 
        PCPlayer.enabled = false;
        PCPlayer.transform.position = teleportTarget.position;
        PCPlayer.enabled = true;
        audioSource.Play();
        BGMusic.volume = 0.34f;
    }

    private void TravelToFuture(SelectEnterEventArgs args)
    {
        targetPos = PCPlayer.transform.position;
        targetPos.x = targetPos.x + 28.71f;
        teleportTarget.position = targetPos;
        xrOrigin.MoveCameraToWorldLocation(teleportTarget.position);
        PCPlayer.enabled = false;
        PCPlayer.transform.position = teleportTarget.position;
        PCPlayer.enabled = true;
        audioSource.Play();
        BGMusic.volume = 0.2f;

        keyTeleport = true;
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
