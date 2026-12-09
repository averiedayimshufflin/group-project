using UnityEngine;
using UnityEngine.InputSystem;
using Unity.XR.CoreUtils;

public class player : MonoBehaviour
{
    public float speed = 4f; //moving speed
    public float grav = -9.81f; //gravity
    public static float sensitivity = 6.7f;
    public static float sensiAfterTrans = 6.7f / 17f; //real sensitivity after divided by 17 
    public Camera pcCamera;
    

    private CharacterController controller;
    private Vector3 velocity;
    private bool grounded; // is grounded
    private Transform playerPos;
    private float cameraVertical = 0f; // vertical angle of PC camera

    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerPos = GetComponent<Transform>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        sensitivity = 6.7f;
        sensiAfterTrans = 6.7f / 17f;

        pcCamera.transform.localRotation = Quaternion.identity;
    }

    void Update()
    {
        if(UI.isPC) 
        {
            Move();
            Cam();
        }
    }

    void Move()
    {
        Vector2 input = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) input.y += 1;
        if (Keyboard.current.sKey.isPressed) input.y -= 1;
        if (Keyboard.current.aKey.isPressed) input.x -= 1;
        if (Keyboard.current.dKey.isPressed) input.x += 1;

        Vector3 move = playerPos.right * input.x + playerPos.forward * input.y;
        controller.Move(move * speed * Time.deltaTime);

        // falling movement
        grounded = controller.isGrounded;
        if (grounded && velocity.y < 0) {velocity.y = -1f;}
        velocity.y += grav * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void Cam()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return; // return when using menu
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        // Cam horizontal spin
        playerPos.Rotate(Vector3.up * mouseDelta.x * sensiAfterTrans);
        // Cam vertical spin
        cameraVertical -= mouseDelta.y * sensiAfterTrans;
        cameraVertical = Mathf.Clamp(cameraVertical, -85f, 89.5f);
        pcCamera.transform.localRotation = Quaternion.Euler(cameraVertical, 0f, 0f);
    }
}
