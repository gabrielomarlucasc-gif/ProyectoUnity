using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{

    public static UIManager instance;
    public GameObject WinScreen;

    void Awake()
    {
        instance = this;
    }

    public void ShowWinScreen()
    {
            WinScreen.SetActive(true);
    }

    
    // Aquí puedes agregar variables y métodos para gestionar la interfaz de usuario (UI)
}
