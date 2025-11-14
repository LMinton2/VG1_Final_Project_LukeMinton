using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorControllerWilds : MonoBehaviour
{
    void OnTriggerStay2D(Collider2D other)
    {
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
    }
}
