using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Playerscript : MonoBehaviour
{
    // =========================
    // MOVIMIENTO DEL JUGADOR
    // =========================
    public float MinSpeed = 15f;   // Velocidad normal
    public float MaxSpeed = 20f;   // Velocidad al correr (Shift)
    private float speed;           // Velocidad actual

    // =========================
    // SALTO
    // =========================
    public float jumpForce = 2f;   // Fuerza del salto
    public bool IsGrounded;        // ¿Está tocando el suelo?
    public bool Iswin;             // ¿Ya ganó?

    // =========================
    // CÁMARA (MOUSE)
    // =========================
    public float Sensitivity = 2f; // Sensibilidad del mouse
    public float limitX = 45f;     // Límite vertical de la cámara
    public Transform cam;         // Referencia a la cámara

    private float rotationX;      // Rotación vertical
    private float rotationY;      // Rotación horizontal (no se usa mucho)

    private Rigidbody rb;         // Rigidbody del jugador

    // =========================
    // SPAWN POINT
    // =========================
    public Transform spawnPoint;  // Punto donde reaparece si muere

    void Start()
    {
        // Obtener el Rigidbody del jugador
        rb = GetComponent<Rigidbody>();

        // Bloquear el mouse en el centro de la pantalla
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Iniciar la rotación de la cámara correctamente
        rotationX = cam.localEulerAngles.x;
    }

    void Update()
    {
        // =========================
        // MOVIMIENTO
        // =========================

        // Solo se mueve si no ganó y no está en pausa
        if (!Iswin && !UIManager.instance.Pause)
        {
            float x = Input.GetAxis("Horizontal"); // A y D
            float y = Input.GetAxis("Vertical");   // W y S

            // Si presiona Shift corre, si no camina
            speed = Input.GetKey(KeyCode.LeftShift) ? MaxSpeed : MinSpeed;

            Vector3 move = new Vector3(x, 0, y) * speed * Time.deltaTime;
            rb.MovePosition(rb.position + transform.TransformDirection(move));

            // =========================
            // SALTO
            // =========================
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Jump();
            }

            // =========================
            // CÁMARA (MOUSE)
            // =========================

            float mouseX = Input.GetAxis("Mouse X") * Sensitivity * 100f * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * Sensitivity * 100f * Time.deltaTime;

            // Rotación vertical
            rotationX -= mouseY;
            rotationX = Mathf.Clamp(rotationX, -limitX, limitX);

            cam.localRotation = Quaternion.Euler(rotationX, 0, 0);

            // Rotación horizontal del jugador
            transform.rotation *= Quaternion.Euler(0, mouseX, 0);

            // =========================
            // PAUSA
            // =========================
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                UIManager.instance.ShowPauseScreen();
            }
        }
    }

    // =========================
    // FUNCIÓN DE SALTO
    // =========================
    void Jump()
    {
        if (IsGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    // =========================
    // COLISIONES
    // =========================
    void OnCollisionEnter(Collision collision)
    {
        // Detectar suelo
        if (collision.gameObject.CompareTag("Ground"))
        {
            IsGrounded = true;
        }

        // Zona de muerte → volver al spawn
        if (collision.gameObject.CompareTag("DeathZone"))
        {
            transform.position = spawnPoint.position;
        }

        // Zona de victoria
        if (collision.gameObject.CompareTag("End") && !Iswin)
        {
            UIManager.instance.ShowWinScreen();
            Iswin = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        // Cuando deja de tocar el suelo
        if (collision.gameObject.CompareTag("Ground"))
        {
            IsGrounded = false;
        }
    }
}
