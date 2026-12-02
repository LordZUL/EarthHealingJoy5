using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    void Start()
    {
        MusicManager.Instance.PlayMusic("MainMenuMusic");
    }


    public void Play()
    {

        
        SoundManager.Instance.PlaySound2D("click");
        SceneManager.LoadScene("E-Waste_Models_Global");
    }

    public void Quit()
    {
        Application.Quit();
    }
}
