using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EnemyStats : MonoBehaviour
{
    public static EnemyStats instance;
    public TextMeshProUGUI enemyStatsText;
    void Awake()
    {
        instance = this;
    }
}
