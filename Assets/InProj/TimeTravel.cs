using UnityEngine;
using Unity.XR.CoreUtils;

public class TimeTravel : MonoBehaviour
{
    [SerializeField] private XROrigin xrOrigin;
    [SerializeField] private Transform pastTarget;
    [SerializeField] private Transform futureTarget;
    [SerializeField] private bool preserveRoomOffset;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioSource BGMusic;
    public CharacterController PCPlayer;
    public Rigidbody key;

    private bool keyTeleport;

    public bool IsInFuture { get; private set; }

    public void TravelToPast()
    {
        Travel(pastTarget, false);
    }

    public void TravelToFuture()
    {
        Travel(futureTarget, true);
    }

    private void Travel(Transform destination, bool future)
    {
        if (destination == null || (preserveRoomOffset && future == IsInFuture))
            return;

        var departure = IsInFuture ? futureTarget : pastTarget;
        bool useOffset = preserveRoomOffset && departure != null;
        var offset = useOffset ? destination.position - departure.position : Vector3.zero;

        if (xrOrigin != null && xrOrigin.isActiveAndEnabled && xrOrigin.Camera != null)
        {
            if (useOffset)
                xrOrigin.Origin.transform.position += offset;
            else
                xrOrigin.MoveCameraToWorldLocation(destination.position);
        }

        if (PCPlayer != null)
        {
            bool wasEnabled = PCPlayer.enabled;
            PCPlayer.enabled = false;
            PCPlayer.transform.position = useOffset ? PCPlayer.transform.position + offset : destination.position;
            PCPlayer.enabled = wasEnabled;
        }

        IsInFuture = future;
        if (audioSource != null)
            audioSource.Play();
        if (BGMusic != null)
            BGMusic.volume = future ? 0.1f : 0.4f;
        if (future && key != null)
            keyTeleport = true;
    }

    private void FixedUpdate()
    {
        if (key == null)
            return;

        key.isKinematic = !CandleLit.isLit;

        if (!keyTeleport)
            return;

        key.isKinematic = true;
        if (key.TryGetComponent<Collider>(out var keyCollider))
            keyCollider.enabled = false;
        key.transform.SetPositionAndRotation(new Vector3(39.9f, 3.6f, 1.235f), Quaternion.Euler(-90f, 0f, 0f));
        keyTeleport = false;
    }
}
