using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Cabinet : MonoBehaviour
{
    private UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor socket;
    public GameObject keyhole;
    public GameObject success;
    void Start()
    {
        socket = keyhole.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor>();        
        socket.selectEntered.AddListener(OnKeyInserted);
        socket.selectExited.AddListener(OnKeyRemoved);
        success.SetActive(false);
    }

    void OnKeyInserted(SelectEnterEventArgs args)
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
        success.SetActive(true);
    }

    void OnKeyRemoved(SelectExitEventArgs args)
    {

    }
}