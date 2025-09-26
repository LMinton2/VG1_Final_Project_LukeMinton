using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class CombatMenu : MonoBehaviour
{
    public static CombatMenu instance;
    public TextMeshProUGUI CharacterStats;

    void Awake()
    {
        instance = this;
    }

    public GameObject Character1;
   
    public void FillData()
    {
        CharacterStats.GetComponent<TextMeshProUGUI>().text = "Hello";
    }

    void Update()
    {

    }
}

