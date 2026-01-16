using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Playerscript : MonoBehaviour
{
    // Movimiento
    public float MinSpeed = 15f;
    public float MaxSpeed = 20f;
    private float speed;

    // Salto
    public float jumpForce = 2f;
    public bool IsGrounded;
    public bool Iswin;

    // Cámara
    public float Sensitivity = 2f;
    public float limitX = 45f;
    public Transform cam;

    private float rotationX;
    private float rotationY;

    private Rigidbody rb;

    // Spawn point
    public Transform spawnPoint;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Movimiento

        if (!Iswin && !UIManager.instance.Pause)
        {
           float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        speed = Input.GetKey(KeyCode.LeftShift) ? MaxSpeed : MinSpeed;

        Vector3 move = new Vector3(x, 0, y) * speed * Time.deltaTime;
        rb.MovePosition(rb.position + transform.TransformDirection(move));

        // Salto
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }

        // Cámara (mouse)
        float mouseX = Input.GetAxis("Mouse X") * Sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * Sensitivity;

        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -limitX, limitX);

        cam.localRotation = Quaternion.Euler(rotationX, 0, 0);
        transform.rotation *= Quaternion.Euler(0, mouseX, 0); 

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UIManager.instance.ShowPauseScreen();


        }
        
    }

    void Jump()
    {
        if (IsGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            IsGrounded = true;
        }

        if (collision.gameObject.CompareTag("DeathZone"))
        {
            transform.position = spawnPoint.position;
        }

        if (collision.gameObject.CompareTag("End") && !Iswin)
        {
            UIManager.instance.ShowWinScreen();
            Iswin = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            IsGrounded = false;
        }
    }
    }
}

