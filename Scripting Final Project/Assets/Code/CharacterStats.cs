using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CharacterStats : MonoBehaviour
{
    public static CharacterStats instance;
    public TextMeshProUGUI characterStatsText;
    void Awake()
    {
        instance = this;
        //characterStatsText = GetComponent<TextMeshProUGUI>();
        //characterStatsText.text = "hello";
    }
}
