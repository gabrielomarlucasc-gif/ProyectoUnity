using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class UIManager : MonoBehaviour
{

    public static UIManager instance;

    public TextMeshProUGUI TimeCounterGameplay;
    public TextMeshProUGUI TimeCounterWin;
    private float TimeSeconds;
    private int TimeMinutes;
    private bool Win;
    public GameObject WinScreen;

    void Awake()
    {
        instance = this;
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

    void Update()
    {
        if (!Win)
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
