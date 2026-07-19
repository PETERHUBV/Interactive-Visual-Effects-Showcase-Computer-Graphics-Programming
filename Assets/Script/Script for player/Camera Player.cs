
using UnityEngine;

public class CameraPlayer : MonoBehaviour
{

    [Header("Player")]
    public Transform player;
    [Header("Front View")]
    public float frontDistance = 4f;
    public float frontHeight = 1.7f; //2.5

    [Header("Third Person View")]
    public float thirdPersonDistance = 8f; //35
    public float thirdPersonHeight = 3f;   //50

    [Header("Camera Settings")]
    public float mouseSensitivity = 3f;
    public float smoothSpeed = 10f;

    [Header("Camera Control Limits")]
    public float minPitch = -60f; //-80
    public float maxPitch = 70f;  //80



    [Header("Switch View Press V")]
    public KeyCode V;

    private float yaw;
    private float pitch;
    private bool thirdPerson = false;

    private Vector3 velocity = Vector3.zero;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        yaw = player.eulerAngles.y;
        pitch = 0f;
    }

    void Update()
    {
        // Switch First to Third View
        if (Input.GetKeyDown(KeyCode.V))
        {
            thirdPerson = !thirdPerson;
        }

        // Mouse Control Camera
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // Rotate player with camera
        player.rotation = Quaternion.Euler(0f, yaw, 0f);


        Vector3 targetPosition;

        if (thirdPerson)
        {
            // Third person Player
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

            Vector3 offset = rotation * new Vector3(
                0f,
                thirdPersonHeight,
                -thirdPersonDistance
            );

            targetPosition = player.position + offset;
        }
        else
        {
            // First Person View
            Quaternion rotation = Quaternion.Euler(-pitch, yaw + 180f, 0f);

            Vector3 offset = rotation * new Vector3(
                0f,
                frontHeight,
                frontDistance
            );

            targetPosition = player.position + offset;
        }


        // Smooth Camera Movement
        transform.position = Vector3.SmoothDamp(
      transform.position,
      targetPosition,
      ref velocity,
      1f / smoothSpeed
          );


       
        transform.LookAt(
            player.position + Vector3.up * frontHeight
        );
    }
}