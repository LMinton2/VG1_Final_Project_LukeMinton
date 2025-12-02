using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorControllerWilds : MonoBehaviour
{
    public GameObject wildsText;
    public GameObject warning;
    void OnTriggerStay2D(Collider2D other)
    {
        wildsText.SetActive(true);
        if (CharacterData.party.Count > 0)
        {
            if (other.gameObject.GetComponent<PlayerController>())
            {
                if (Input.GetKey(KeyCode.W))
                {
                    WildsMenuController.instance.Show();
                }
            }
        }
        else
        {
            warning.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<PlayerController>())
        {
            wildsText.SetActive(false);
            warning.SetActive(false);
        }
    }
}
