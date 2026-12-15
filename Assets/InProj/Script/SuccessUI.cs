using UnityEngine;

public class SuccessUI : MonoBehaviour
{
    public Transform cameraTransform;   
    public float distance = 2f;        
    public float heightOffset = 0f;     
    public bool lockY = true;           

    void LateUpdate()
    {
        if (cameraTransform == null) return;

        transform.position = cameraTransform.position + cameraTransform.forward * distance + Vector3.up * heightOffset;

        if (lockY)
        {
            Vector3 dir = transform.position - cameraTransform.position;
            dir.y = 0;
            if (dir.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.LookRotation(-dir);
        }
        else
        {
            transform.rotation = Quaternion.LookRotation(transform.position - cameraTransform.position);
        }
    }
}