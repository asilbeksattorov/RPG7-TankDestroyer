using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float crouchSpeed = 3f;
    public float mouseSensitivity = 2f;
    public float gravity = -20f;
    public float jumpHeight = 1.5f;
    private float rotationX = 0f;
    private CharacterController controller;
    private Vector3 velocity;
    private bool isCrouching = false;
    private float normalHeight = 1.8f;
    private float crouchHeightValue = 0.9f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        gameObject.tag = "Player";
    }

    void Update()
    {
        // FIX: O'yin pauzada bo'lganda (Win/GameOver/MissionComplete paneli ochiq,
        // Time.timeScale = 0) hech qanday harakat va kamera aylanishi bo'lmasin.
        // Bu paytgacha CharacterController.Move() Time.deltaTime tufayli to'xtagan
        // bo'lsa-da, sichqoncha bilan kamerani aylantirish hali ham ishlayotgan edi.
        if (Time.timeScale == 0f) return;

        // O'tirish (Ctrl)
        if (Input.GetKey(KeyCode.LeftControl))
        {
            isCrouching = true;
            controller.height = crouchHeightValue;
            controller.center = new Vector3(0, 0.45f, 0);
            Camera.main.transform.localPosition = new Vector3(0, 0.6f, 0);
        }
        else
        {
            isCrouching = false;
            controller.height = normalHeight;
            controller.center = new Vector3(0, 0.9f, 0);
            Camera.main.transform.localPosition = new Vector3(0, 1.7f, 0);
        }

        // Harakat tezligi
        float speed = isCrouching ? crouchSpeed : moveSpeed;
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 move = transform.right * h + transform.forward * v;

        // Sakrash (Space)
        if (Input.GetKeyDown(KeyCode.Space) && controller.isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Gravitatsiya
        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;
        velocity.y += gravity * Time.deltaTime;
        controller.Move((move * speed + velocity) * Time.deltaTime);

        // Sichqoncha kamera
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -80f, 80f);
        Camera.main.transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }
}
