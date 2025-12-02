using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorControllerTavern : MonoBehaviour
{
    public GameObject tavernText;
    void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.GetComponent<PlayerController>())
        {
            tavernText.SetActive(true);
            if(Input.GetKey(KeyCode.W))
            {
                SceneManager.LoadScene("Tavern");
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<PlayerController>())
        {
            tavernText.SetActive(false);
        }
    }
}
