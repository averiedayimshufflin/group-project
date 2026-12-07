using UnityEngine;
using Unity.XR.CoreUtils;

public class TimeTravel : MonoBehaviour
{
    [SerializeField] private XROrigin xrOrigin;
    [SerializeField] private Transform pastTarget;
    [SerializeField] private Transform futureTarget;

    [SerializeField] private AudioSource audioSource;

    [SerializeField] private AudioSource BGMusic;
    public CharacterController PCPlayer;
    public Rigidbody key;
    private bool keyTeleport = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void TravelToPast()
    {
        xrOrigin.MoveCameraToWorldLocation(pastTarget.position); 
        PCPlayer.enabled = false;
        PCPlayer.transform.position = pastTarget.position;
        PCPlayer.enabled = true;
        audioSource.Play();
        BGMusic.volume = 0.4f;
    }

    public void TravelToFuture()
    {
        xrOrigin.MoveCameraToWorldLocation(futureTarget.position);
        PCPlayer.enabled = false;
        PCPlayer.transform.position = futureTarget.position;
        PCPlayer.enabled = true;
        audioSource.Play();
        BGMusic.volume = 0.1f;

        keyTeleport = true;
    }

    void FixedUpdate()
    {
        key.isKinematic = !(CandleLit.isLit);

        if (keyTeleport)
        {
            key.isKinematic = true;
        // 2. 彻底关掉它的碰撞体（让它变成幽灵）
            var keyCollider = key.GetComponent<Collider>();
            if (keyCollider != null) keyCollider.enabled = false;

        // 3. 传送到墙里
            key.transform.position = new Vector3(39.9f, 3.6f, 1.235f);
            key.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);

        // 4. 保持 Kinematic 和 Collider 关闭，不要恢复！
        // 因为一旦恢复，物理引擎就会把它从墙里强行挤出去。
        
            keyTeleport = false;
        }

    }
}
