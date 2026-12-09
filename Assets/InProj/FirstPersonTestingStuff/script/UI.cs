using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.UI;
using TMPro;
using Unity.XR.CoreUtils;

public class UI : MonoBehaviour // press esc to open menu
{
    public GameObject menu;
    public Toggle device;
    public Slider sensitivity;
    public TMP_InputField sensValue;
    public XROrigin xrOri;
    public Camera pcCamera;
    public Camera vrCamera;
    public GameObject camOffset;
    public GameObject leftCon;
    public GameObject rightCon;
    public static bool isPC;

    private bool isMenuOpen = false;

    void Awake()
    {
        menu.SetActive(false);
        
        device.onValueChanged.AddListener(DeviceChanged); // when toggle change stat, call DeviceChanged
        sensitivity.onValueChanged.AddListener(SensChanged); // when slider change value call SensChanged
        sensValue.onSubmit.AddListener(SensTMPChanged); // when input bar change text call SensTMPChanged

    }

    void Start()
    {
        device.SetIsOnWithoutNotify(false);
        DeviceChanged(false); // initiallize control method to VR
        sensitivity.value = 6.7f;
    }

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            menuMethod();
        }
    }

    void menuMethod()
    {
        isMenuOpen = !isMenuOpen;
        menu.SetActive(isMenuOpen);

        if (isMenuOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f; // Pause game
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Time.timeScale = 1f;
        }
    }

    void DeviceChanged(bool isOn) // IsOn is true when in PC Status | when toggle changed
    {
        isPC = isOn;
        vrCamera.gameObject.SetActive(!isOn); //ban VR becuase it limit change transform directly
        pcCamera.GetComponent<AudioListener>().enabled = isOn;
        vrCamera.GetComponent<AudioListener>().enabled = !isOn;

        leftCon.SetActive(!isOn);
        rightCon.SetActive(!isOn);
        if (isOn)
        {
            vrCamera.transform.localRotation = Quaternion.identity;
            Vector3 vrPos = vrCamera.transform.position;
            pcCamera.transform.position = new Vector3(vrPos.x, pcCamera.transform.position.y, vrPos.z);
        } else
        {
            Vector3 pcPos = pcCamera.transform.position;
            vrCamera.transform.position = new Vector3(pcPos.x, vrCamera.transform.position.y, pcPos.z);
        }
        Debug.Log("IsPC: " + isOn);
    }

    void SensChanged(float value) // when slider changed range 0 to 10
    {
        player.sensitivity = value;
        player.sensiAfterTrans = value / 17f;
        sensValue.SetTextWithoutNotify(value.ToString("F3"));
        sensitivity.SetValueWithoutNotify(value);
        Debug.Log("Sensitivity Value: " + value);
    }

    void SensTMPChanged(string input) // when TMP changed
    {
        float.TryParse(input,out float value);
        if (value > 10)
        {
            sensValue.SetTextWithoutNotify("10");
            value = 10f;
        }
        if (value < 0)
        {
            sensValue.SetTextWithoutNotify("0");
            value = 0f;
        }
        player.sensitivity = value;
        player.sensiAfterTrans = value / 17f;
        sensValue.SetTextWithoutNotify(value.ToString("F3"));
        sensitivity.SetValueWithoutNotify(value);
        Debug.Log("Sensitivity Value: " + value);
    }
    
}