using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using System.Linq;
using Unity.VisualScripting.FullSerializer;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CombatMenu : MonoBehaviour
{
    public static CombatMenu instance;
    public TextMeshProUGUI CharacterStats;
    public TextMeshProUGUI EnemyStats;
    public Button Player;
    public Button Enemy;

    public GameObject MainCombat;
    public GameObject EndMenu;
    public TextMeshProUGUI EndText;

    public bool turn;
    List<Character> combat = new List<Character>();

    Character Raven = CharacterData.party[0];

    int activeSkill;

    Character Benj = new Character(1, 1, 1, "BenjPress", CharacterClass.Enemy, 1, true, 250, 100, 100, 10, 10, 95, 0);
    void Awake()
    {
        instance = this;
        EndMenu.SetActive(false);
        turn = false;
        FillData();
        FillDataEnemy();

        combat.Add(Raven); //make a function to initialize combat based on looping through party and enemy
        combat.Add(Benj);

        combat = combat.OrderByDescending(combat => combat.speed).ToList();
        StartCoroutine(CombatStart());
    }

    public GameObject Character1;
   
    public void FillData()
    {
        CharacterStats.GetComponent<TextMeshProUGUI>().text = 
            Raven.name
            + "\n " + Raven.characterclass.ToString()
            + "\n Level: " + Raven.level.ToString()
            + "\n Health: " + Raven.health.ToString()
            + "\n Attack: " + Raven.attack.ToString()
            + "\n Accuracy: " + Raven.accuracy.ToString()
            + "\n Crit: " + Raven.crit.ToString()
            + "\n Dodge: " + Raven.dodge.ToString()
            + "\n Speed: " + Raven.speed.ToString();
    }

    public void FillDataEnemy()
    {
        EnemyStats.GetComponent<TextMeshProUGUI>().text =
            Benj.name
            + "\n " + Benj.characterclass.ToString()
            + "\n Level: " + Benj.level.ToString()
            + "\n Health: " + Benj.health.ToString()
            + "\n Attack: " + Benj.attack.ToString()
            + "\n Accuracy: " + Benj.accuracy.ToString()
            + "\n Crit: " + Benj.crit.ToString()
            + "\n Dodge: " + Benj.dodge.ToString()
            + "\n Speed: " + Benj.speed.ToString();
    }

    /*
    public void TurnOrder() //this is gonna be hell
    {//ok so make sense of this later
        //create a variable in each structure, use this loop to assign it based off speed in incremental order
        //every time an action takes place, subtract 1 from the variable of each character
        //search for entity with 0, then it is their turn
        combat = combat.OrderBy(combat => combat.speed).ToList();
    }
    */

    public void SetActiveSkill1()
    {
        activeSkill = 0;
        //once class specific info is filled, indexing skills list should be easy?
        //just declare index int here and adjust with each button
    }

    public void SetActiveSkill2()
    {
        activeSkill = 1;
    }

    public void SetActiveSkill3()
    {
        activeSkill = 2;
    }

    public void Attack()
    {
        if (Raven.characterclass == CharacterClass.Warrior)
        {
            Benj.health -= (int)(Raven.attack * CharacterData.warriorSkills[activeSkill]);
            print((Raven.attack * CharacterData.warriorSkills[activeSkill]));
        }
        Enemy.interactable = false;
        turn = true;
    }
    IEnumerator CombatStart()
    {
        //while loop with for loop inside to simulate combat
        while (Raven.alive && Benj.alive)
        {
            //print("looping");
            for (int i = 0; i < combat.Count; i++)
            {
                var actor = combat[i];
                print(actor.name);
                if (actor.characterclass != CharacterClass.Enemy)
                {
                    print("player turn");
                    Enemy.interactable = true;
                    Player.interactable = true;
                    yield return new WaitUntil(() => turn == true);
                    if (Benj.health <= 0)
                    {
                        Benj.health = 0;
                        Benj.alive = false;
                        FillDataEnemy();
                        break;
                    }
                    turn = false;
                }
                else
                {
                    print("enemy turn");
                    yield return new WaitForSeconds(1f);
                    Raven.health -= 1;
                    if (Raven.health <= 0)
                    {
                        Raven.health = 0;
                        Raven.alive = false;
                        FillData();
                        break;
                    }
                }
                FillData();
                FillDataEnemy();
                yield return null;
            }
        }
        print("Combat ended");
        End();
    }

    public void End()
    {
        MainCombat.SetActive(false);
        EndMenu.SetActive(true);
        if (Raven.alive)
        {
            EndText.GetComponent<TextMeshProUGUI>().text = "Victory";
        }
        else
        {
            EndText.GetComponent<TextMeshProUGUI>().text = "Defeat";
        }
    }
    public void Return()
    {
        //add some code to reset player state cleanly
        Raven.health = 100;
        SceneManager.LoadScene("SampleScene");
    }
}

