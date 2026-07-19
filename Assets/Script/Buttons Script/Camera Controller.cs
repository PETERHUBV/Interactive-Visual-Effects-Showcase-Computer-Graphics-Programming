using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float mouseSensitivity = 2f;

    public bool canMove = false;

    private float xRotation = 0f;
    private float yRotation = 0f;


    void Update()
    {
        if (!canMove)
            return;


    
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;


        yRotation += mouseX;
        xRotation -= mouseY;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);


        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);


 
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");


        Vector3 movement = transform.right * x + transform.forward * z;

        transform.position += movement * moveSpeed * Time.deltaTime;
    }


    public void ToggleCamera()
    {
        canMove = !canMove;
    }
}
