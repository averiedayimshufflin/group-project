using UnityEngine;

public class VRFootsteps : MonoBehaviour
{
    [SerializeField] private AudioSource footstepAudio;
    [SerializeField] private float movementThreshold = 0.05f;
    [SerializeField] private float fadeSpeed = 5f;

    private Vector3 lastPosition;
    private bool isMoving;

    private void Start()
    {
        lastPosition = transform.position;
        footstepAudio.volume = 0f;
    }

    private void Update()
    {
        Vector3 movement = transform.position - lastPosition;
        movement.y = 0f;

        lastPosition = transform.position;

        isMoving = movement.magnitude / Time.deltaTime
                   > movementThreshold;

        float targetVolume = isMoving ? 0.7f : 0f;

        footstepAudio.volume = Mathf.MoveTowards(
            footstepAudio.volume,
            targetVolume,
            fadeSpeed * Time.deltaTime
        );
    }
}