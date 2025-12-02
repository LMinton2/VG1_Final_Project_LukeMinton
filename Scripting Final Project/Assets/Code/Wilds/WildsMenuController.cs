using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WildsMenuController : MonoBehaviour
{

    public GameObject Player;
    public static WildsMenuController instance;
    public Button boss1;
    public Button boss2;
    public Button boss3;

    void Awake()
    {
        instance = this;
        boss2.interactable = false;
        boss3.interactable = false;
        Hide();
    }

    public void Show()
    {
        gameObject.SetActive(true);
        Player.gameObject.GetComponent<PlayerController>().enabled = false;

        boss2.interactable = CharacterData.boss2;
        boss3.interactable= CharacterData.boss3;

    }

    public void Hide()
    {
        gameObject.SetActive(false);
        Player.gameObject.GetComponent<PlayerController>().enabled = true;
    }

    public void Boss1()
    {
        SceneManager.LoadScene("Wilds");
    }

    public void Boss2()
    {
        SceneManager.LoadScene("Wilds2");
    }

    public void Boss3()
    {
        SceneManager.LoadScene("Wilds3");
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            this.Hide();
        }
    }
}
