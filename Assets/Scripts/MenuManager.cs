using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void StartBut()
    {
        SceneManager.LoadScene(1);
        Time.timeScale = 1f;

    }


    public void ExitBut()
    {
        Debug.Log("Игра закрылась");
        Application.Quit();

    }







}
