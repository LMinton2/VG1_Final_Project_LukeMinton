using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorControllerGuild : MonoBehaviour
{
    public GameObject guildText;
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<PlayerController>())
        {
            guildText.SetActive(true);
            if (Input.GetKey(KeyCode.W))
            {
                SceneManager.LoadScene("Guild");
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<PlayerController>())
        {
            guildText.SetActive(false);
        }
    }
}
