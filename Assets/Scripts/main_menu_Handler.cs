using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class main_menu_Handler : MonoBehaviour
{



    void Update()
    {
        // اگر دکمه Back (Escape در Editor) فشار داده شد
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            
                SceneManager.LoadScene("Menu");
            
           
        }
    }

    public void Play_butten()
    {
        GameManager.Instance.playerData.score = 0;
        GameManager.Instance.playerData.position = Vector3.zero;
        GameManager.Instance.playerData.boughtLife = false;

        PlayerPrefs.SetInt("SavedCoins", 0);
        PlayerPrefs.SetFloat("SavedPosX", 0);
        PlayerPrefs.SetFloat("SavedPosY", 0);
        PlayerPrefs.SetFloat("SavedPosZ", 0);
        PlayerPrefs.SetFloat("PurchaseLifes", 0);

        SceneManager.LoadScene("Game");
    }

    public void shop_butten()
    {
        GameManager.Instance.playerData.score = 0;
        GameManager.Instance.playerData.position = Vector3.zero;

        PlayerPrefs.SetInt("SavedCoins", 0); // ذخیره‌ی سکه‌ها
        PlayerPrefs.SetFloat("SavedPosX", 0);
        PlayerPrefs.SetFloat("SavedPosY", 0);
        PlayerPrefs.SetFloat("SavedPosZ", 0);

        SceneManager.LoadScene("Shop");
    }

    public void exit_butten()
    {
        Application.Quit();
    }
}
