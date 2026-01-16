using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class UIManager : MonoBehaviour
{

    public static UIManager instance;

    public TextMeshProUGUI TimeCounterGameplay;
    private float TimeSeconds;
    private int TimeMinutes;
    public GameObject WinScreen;

    void Awake()
    {
        instance = this;
    }

    public void ShowWinScreen()
    {
            WinScreen.SetActive(true);
    }

    void Update()
    {
        TimeSeconds += Time.deltaTime;
        if (TimeSeconds >= 59)
        {
            TimeMinutes++;
            TimeSeconds = 0;
        }
        TimeCounterGameplay.text = " Tiempo " + TimeMinutes + " : " + Mathf.Ceil(TimeSeconds);

    }

    
    // Aquí puedes agregar variables y métodos para gestionar la interfaz de usuario (UI)
}
