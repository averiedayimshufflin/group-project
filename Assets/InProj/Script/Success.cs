using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Success : MonoBehaviour
{
    public ButtonMaterial buttonTrueR1;
    public ButtonMaterial buttonFalseR11;
    public ButtonMaterial buttonFalseR12;
    public ButtonMaterial buttonTrueR2;
    public ButtonMaterial buttonFalseR21;
    public ButtonMaterial buttonFalseR22;
    public ButtonMaterial buttonTrueR3;
    public ButtonMaterial buttonFalseR31;
    public ButtonMaterial buttonFalseR32;
    public ButtonMaterial buttonTrueR4;
    public ButtonMaterial buttonFalseR41;
    public ButtonMaterial buttonFalseR42;
    public GameObject keyhole;
    private UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor socket;
    public GameObject success;
    public bool isSuccess = false;
    [SerializeField]private bool isCodeCorrect;
    [SerializeField]private bool isKeyInserted;
    public AudioSource successSound;

    void Start()
    {
        socket = keyhole.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor>();        
        socket.selectEntered.AddListener(OnKeyInserted);
        socket.selectExited.AddListener(OnKeyRemoved);
        success.SetActive(false);
        isSuccess = false;
    }

    void Update()
    {
        if (buttonTrueR1.isOn && buttonTrueR2.isOn && buttonTrueR3.isOn && buttonTrueR4.isOn && !buttonFalseR11.isOn && !buttonFalseR12.isOn 
            && !buttonFalseR21.isOn && !buttonFalseR22.isOn && !buttonFalseR31.isOn & !buttonFalseR32.isOn && !buttonFalseR41.isOn && !buttonFalseR42.isOn) {
            isCodeCorrect = true;
        } else {isCodeCorrect = false;}
        if (isCodeCorrect && isKeyInserted)
        {
            if (!isSuccess) {successSound.Play();}
            isSuccess = true;
            success.SetActive(true);
        }
    }


    void OnKeyInserted(SelectEnterEventArgs args)
    {
        isKeyInserted = true;
    }

    void OnKeyRemoved(SelectExitEventArgs args)
    {
        isKeyInserted = false;
    }
}
