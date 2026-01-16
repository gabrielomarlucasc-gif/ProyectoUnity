using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    // =========================
    // INSTANCIA GLOBAL (SINGLETON)
    // =========================
    public static UIManager instance;

    // =========================
    // CONTADOR DE TIEMPO
    // =========================
    public TextMeshProUGUI TimeCounterGameplay; // Texto durante el juego
    public TextMeshProUGUI TimeCounterWin;      // Texto al ganar

    private float TimeSeconds; // Segundos
    private int TimeMinutes;  // Minutos

    // =========================
    // BOTONES
    // =========================
    public Button RetryButton;        // Botón de reintentar
    public Button MainButtonPause;    // Botón de menú desde pausa
    public Button MainButton;         // Botón de menú desde victoria
    public Button ContinueButton;     // Botón de continuar

    // =========================
    // ESTADOS
    // =========================
    private bool Win;     // ¿Ya ganó?
    public bool Pause;   // ¿Está en pausa?

    // =========================
    // PANTALLAS
    // =========================
    public GameObject WinScreen;     // Pantalla de victoria
    public GameObject PauseScreen;   // Pantalla de pausa

    void Awake()
    {
        // Guardar referencia global
        instance = this;

        // =========================
        // BOTÓN REINTENTAR
        // =========================
        RetryButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            Time.timeScale = 1f;
        });

        // =========================
        // BOTÓN CONTINUAR
        // =========================
        ContinueButton.onClick.AddListener(() =>
        {
            PauseScreen.SetActive(false);
            TimeCounterGameplay.gameObject.SetActive(true);
            Pause = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        });

        // =========================
        // BOTÓN MENÚ (DESDE WIN)
        // =========================
        MainButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene(0);
            Time.timeScale = 1f;
        });

        // =========================
        // BOTÓN MENÚ (DESDE PAUSA)
        // =========================
        MainButtonPause.onClick.AddListener(() =>
        {
            SceneManager.LoadScene(0);
            Time.timeScale = 1f;
        });
    }

    // =========================
    // MOSTRAR PANTALLA DE VICTORIA
    // =========================
    public void ShowWinScreen()
    {
        WinScreen.SetActive(true);
        Win = true;

        TimeCounterWin.text = " Tiempo Final " + TimeMinutes + " : " + Mathf.Ceil(TimeSeconds);
        TimeCounterGameplay.gameObject.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // =========================
    // MOSTRAR PANTALLA DE PAUSA
    // =========================
    public void ShowPauseScreen()
    {
        PauseScreen.SetActive(true);
        TimeCounterGameplay.gameObject.SetActive(false);
        Pause = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        // =========================
        // CONTADOR DE TIEMPO
        // =========================
        if (!Win && !Pause)
        {
            TimeSeconds += Time.deltaTime;

            if (TimeSeconds >= 59)
            {
                TimeMinutes++;
                TimeSeconds = 0;
            }

            TimeCounterGameplay.text = " Tiempo " + TimeMinutes + " : " + Mathf.Ceil(TimeSeconds);
        }
    }
}
