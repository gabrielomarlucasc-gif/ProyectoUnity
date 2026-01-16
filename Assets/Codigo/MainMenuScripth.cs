using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuScripth : MonoBehaviour
{
    public Button playButton;
    public Button exitButton;
    
    void Awake()
    {
        playButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene(1);

        });

        exitButton.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }
}
