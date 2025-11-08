using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuildManagerController : MonoBehaviour
{
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<PlayerController>())
        {
            if (Input.GetKey(KeyCode.W) && !GuildMenuController.instance.gameObject.activeSelf)
            {
                GuildMenuController.instance.Show();
                other.gameObject.GetComponent<PlayerController>().enabled = false;
            }
        }
    }
}
