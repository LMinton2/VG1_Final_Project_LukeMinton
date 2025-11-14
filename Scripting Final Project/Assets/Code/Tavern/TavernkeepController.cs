using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TavernkeepController : MonoBehaviour
{
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<PlayerController>())
        {
            if (Input.GetKey(KeyCode.W) && !MenuController.instance.gameObject.activeSelf)
            {
                MenuController.instance.Show();  
                MenuController.instance.DropdownChange();
                other.gameObject.GetComponent<PlayerController>().enabled = false; //will need to change this to simply pause most stuff so animations don't break, maybe?
            }
        }
    }
}
