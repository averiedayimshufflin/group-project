using UnityEngine;

public class rightCon : MonoBehaviour
{
    public Camera pcCamera;

    void Update()
    {
        if (UI.isPC)
        {
            Ray ray = pcCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0)); // get the position to the mid of screen
            
            Vector3 targetPos = ray.GetPoint(0.2f);
            targetPos += pcCamera.transform.right * 0.26f; 
            targetPos -= pcCamera.transform.up * 0.15f; // then move it relative to camera
            
            transform.position = targetPos;
            //transform.LocalRotation = pcCamera.rotation.LocalRotation;
        }
    }
}