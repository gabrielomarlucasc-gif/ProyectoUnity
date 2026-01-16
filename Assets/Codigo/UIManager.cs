using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{

    public static UIManager instance;

    public TextMeshProUGUI TimeCounterGameplay;
    public TextMeshProUGUI TimeCounterWin;
    private float TimeSeconds;
    private int TimeMinutes;

    public Button RetryButton;
    public Button MainButtonPause;
    public Button MainButton;
    public Button ContinueButton;

    private bool Win;
    public bool Pause;
    public GameObject WinScreen;
    public GameObject PauseScreen;

    void Awake()
    {
        instance = this;

        RetryButton.onClick.AddListener(() =>
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
            Time.timeScale = 1f;
        });

        ContinueButton.onClick.AddListener(() =>
        {
            PauseScreen.SetActive(false);
            TimeCounterGameplay.gameObject.SetActive(true);
            Pause = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        });

        
        MainButton.onClick.AddListener(() =>
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);
            Time.timeScale = 1f;
        });
        
        MainButtonPause.onClick.AddListener(() =>
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);
            Time.timeScale = 1f;
        });

    }

    public void ShowWinScreen()
    {
            WinScreen.SetActive(true);
            Win = true;
            TimeCounterWin.text = " Tiempo Final " + TimeMinutes + " : " + Mathf.Ceil(TimeSeconds);
            TimeCounterGameplay .gameObject.SetActive(false);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
    }

    public void ShowPauseScreen()
    {
            PauseScreen.SetActive(true);
            TimeCounterGameplay .gameObject.SetActive(false);
            Pause = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
    }

    void Update()
    {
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

    
    // Aquí puedes agregar variables y métodos para gestionar la interfaz de usuario (UI)
}
