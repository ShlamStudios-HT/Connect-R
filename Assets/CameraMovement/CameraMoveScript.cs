using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMoveScript : MonoBehaviour
{
    [SerializeField] public InputActionAsset playerControls;
    [SerializeField] private string pLook = "Movement";

    public Camera camera;

    private InputAction moveAction;


    public Vector2 moveInput { get; private set; }
    float minFov = 4f;
    float maxFov = 90f;
    float sensitivity = 10f;

    // Start is called before the first frame update
    void Awake()
    {
        moveAction = playerControls.FindActionMap("CameraControls").FindAction(pLook);

        moveAction.performed += context => moveInput = context.ReadValue<Vector2>(); //reads the value at the time of the input
        moveAction.canceled += context => moveInput = Vector2.zero; //when no player input, defaults to 0

        

    }

    // Update is called once per frame
    void Update()
    {
        lookFunction();
        float fov = camera.orthographicSize;
        fov += Input.GetAxis("Mouse ScrollWheel") * sensitivity;
        fov = Mathf.Clamp(fov, minFov, maxFov);
        camera.orthographicSize = fov;
    }

    void lookFunction()
    {
        float speed = 0.1f;
        if(moveInput.x != 0)
        {
            camera.transform.position = new Vector3(camera.transform.position.x + moveInput.x * speed , camera.transform.position.y , camera.transform.position.z);
        }
        if (moveInput.y != 0)
        {
            camera.transform.position = new Vector3(camera.transform.position.x, camera.transform.position.y + moveInput.y * speed , camera.transform.position.z);
        }
    }
}
