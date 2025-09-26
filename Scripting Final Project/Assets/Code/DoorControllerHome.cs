using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorControllerHome : MonoBehaviour
{
    void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.GetComponent<PlayerController>())
        {
            if(Input.GetKey(KeyCode.W))
            {
                SceneManager.LoadScene("SampleScene");
            }
        }
    }
}
