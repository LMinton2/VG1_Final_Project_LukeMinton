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
    public Button Player2;
    public Button Player3;
    public Button Player4;
    public Button Enemy;

    public Button Skill1;
    public Button Skill2;
    public Button Skill3;

    public GameObject MainCombat;
    public GameObject EndMenu;
    public TextMeshProUGUI EndText;

    public bool turn;
    public bool skillAccessible;
    public List<Character> combat = new List<Character>();
    public Character first;
    public Character second;
    public Character third;
    public Character fourth;

    
    int activeSkill = -1;

    Character Benj = new Character(-1, 8, 1, "BenjPress", CharacterClass.Enemy, 1, true, 2500, 100, 100, 10, 10, 95, 0);
    void Awake()
    {
        instance = this;
        EndMenu.SetActive(false);
        Player.gameObject.SetActive(false);
        Player2.gameObject.SetActive(false);
        Player3.gameObject.SetActive(false);
        Player4.gameObject.SetActive(false);
        turn = false;
        skillAccessible = false;

        UpdateCast();

        combat = combat.OrderByDescending(combat => combat.speed).ToList();
        StartCoroutine(CombatStart());
    }

    public GameObject Character1;
   
    public void UpdateCast() //update the stats of each character on initialization
    {
        for (int i = 0; i < CharacterData.party.Count; i++) //make a function to initialize combat based on looping through party and enemy
        {
            for (int j = 0; j < 3; j++) // resets cooldowns
            {
                Skill temp = CharacterData.SkillsByClass[CharacterData.party[i].id][j];
                temp.cooldownCounter = 0; // cooldowns are currently shared by all members of the same class
                CharacterData.SkillsByClass[CharacterData.party[i].id][j] = temp;
            }
            combat.Add(CharacterData.party[i]);
        }
        combat.Add(Benj);

        if (CharacterData.party.Count > 0)
        {
            Player.gameObject.SetActive(true);
        }
        if (CharacterData.party.Count > 1)
        {
            Player2.gameObject.SetActive(true);
        }
        if (CharacterData.party.Count > 2)
        {
            Player3.gameObject.SetActive(true);
        }
        if (CharacterData.party.Count > 3)
        {
            Player4.gameObject.SetActive(true);
        }

        for (int i = 0; i < combat.Count; i++)
        {
            Character temp = combat[i];
            temp.attack *= (100 + ((temp.level - 1) * 10));
            temp.health *= (100 + ((temp.level - 1) * 10)); 
            combat[i] = temp;
        }
    }
    public void FillData(Character actor)
    {
        if (actor.characterclass != CharacterClass.Enemy)
        {
            CharacterStats.GetComponent<TextMeshProUGUI>().text =
                actor.name
                + "\n " + actor.characterclass.ToString()
                + "\n Level: " + actor.level.ToString()
                + "\n Health: " + actor.health.ToString()
                + "\n Attack: " + actor.attack.ToString()
                + "\n Accuracy: " + actor.accuracy.ToString()
                + "\n Crit: " + actor.crit.ToString()
                + "\n Dodge: " + actor.dodge.ToString()
                + "\n Speed: " + actor.speed.ToString();
        }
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
        if (skillAccessible)
        {   
            activeSkill = 0;
            UpdateTargetButtons();
        }
        //once class specific info is filled, indexing skills list should be easy?
        //just declare index int here and adjust with each button
    }

    public void SetActiveSkill2()
    {
        if (skillAccessible)
        {
            if (CharacterData.SkillsByClass[actor.id][1].cooldownCounter == 0)
            {
                activeSkill = 1;
                UpdateTargetButtons();
            }
        }
    }

    public void SetActiveSkill3()
    {
        if (skillAccessible)
        {
            if (CharacterData.SkillsByClass[actor.id][2].cooldownCounter == 0)
            {
                activeSkill = 2;
                UpdateTargetButtons();
            }
        }
    }

    public void UpdateTargetButtons()
    {
        Enemy.interactable = false;
        Player.interactable = false;
        Player2.interactable = false;
        Player3.interactable = false;
        Player4.interactable = false;

        Skill currentSkill = CharacterData.SkillsByClass[actor.id][activeSkill];

        if (currentSkill.targetEnemy)
        {
            // enable enemy buttons for targeting
            Enemy.interactable = true;
        }
        else
        {
            // enable ally buttons for targeting
            Player.interactable = true;
            Player2.interactable = true;
            Player3.interactable = true;
            Player4.interactable = true;
        }
    }

    public void TargetSelected(int targetIndex)
    {
        Skill skill = CharacterData.SkillsByClass[actor.id][activeSkill];

        if (skill.targetEnemy)
        {
            // Enemy target (e.g. index 4 for Benj)
            Benj.health -= skill.damageMult * actor.attack; //integrate level ups later
            if (Benj.health <= 0)
            {
                Benj.health = 0;
                Benj.alive = false;
            }
        }
        else
        {
            // Ally target (index 0–3)
            if (targetIndex < CharacterData.party.Count)
            {
                for (int i = 0; i < combat.Count; i++) {
                    Character target = combat[i];
                    if (target.position == targetIndex)
                    {
                        double healAmount = skill.damageMult * actor.attack;
                        target.health += healAmount;
                        if (target.health > CharacterData.healthMult[(int)target.characterclass] * 100)
                        {
                            target.health = CharacterData.healthMult[(int)target.characterclass] * 100;
                        }
                        combat[i] = target;
                    }
                }
            }
        }

        if (activeSkill != 0)
        {
            skill.cooldownCounter = CharacterData.SkillsByClass[actor.id][activeSkill].cooldown;
            CharacterData.SkillsByClass[actor.id][activeSkill] = skill;
        }

        // disable all buttons again
        Enemy.interactable = false;
        Player.interactable = false;
        Player2.interactable = false;
        Player3.interactable = false;
        Player4.interactable = false;

        // refresh UI
        FillData(actor);
        FillDataEnemy();

        // tell the coroutine the player is done
        turn = true;
    }

    void CheckCooldownButtons()
    {
        //just disable buttons based on cooldowns
        if (CharacterData.SkillsByClass[actor.id][0].cooldownCounter > 0)
        {
            Skill1.interactable = false;
        } else
        {
            Skill1.interactable = true;
        }

        if (CharacterData.SkillsByClass[actor.id][1].cooldownCounter > 0)
        {
            Skill2.interactable = false;
        }
        else
        {
            Skill2.interactable = true;
        }

        if (CharacterData.SkillsByClass[actor.id][2].cooldownCounter > 0)
        {
            Skill3.interactable = false;
        }
        else
        {
            Skill3.interactable = true;
        }
    }

    void UpdateCooldowns()
    {
        for (int i = 0; i<3; i++)
        {
            Skill temp = CharacterData.SkillsByClass[actor.id][i];
            temp.cooldownCounter -= 1;
            CharacterData.SkillsByClass[actor.id][i] = temp;
            if (CharacterData.SkillsByClass[actor.id][i].cooldownCounter < 0)
            {
                Skill temp2 = CharacterData.SkillsByClass[actor.id][i];
                temp2.cooldownCounter = 0;
                CharacterData.SkillsByClass[actor.id][i] = temp2;
            }
        }
    }

    int GetTargetIndex()
    {
        int index = -1;
        int minPos = int.MaxValue;
        for (int i = 0; i < combat.Count; i++)
        {
            if (combat[i].characterclass != CharacterClass.Enemy && combat[i].alive)
            {
                if (combat[i].position < minPos)
                {
                    minPos = combat[i].position;
                    index = i;
                }
            }
        }
        return index;
    }
    public bool PartyAlive()
    {
        for (int i = 0; i<CharacterData.party.Count; i++)
        {
            if (CharacterData.party[i].alive)
            {
                return true;
            }
        }
        return false;
    }
    public Character actor;
    IEnumerator CombatStart()
    {
        // Continue until one side is dead
        while (PartyAlive() && Benj.alive)
        {
            // Iterate over all characters each round
            for (int i = 0; i < combat.Count; i++)
            {
                actor = combat[i];

                // Skip dead characters
                if (!actor.alive)
                    continue;


                // ---------- PLAYER TURN ----------
                if (actor.characterclass != CharacterClass.Enemy)
                {
                    Debug.Log("Player turn");
                    skillAccessible = true;
                    CheckCooldownButtons();
                    // Display player stats
                    FillData(actor);
                    FillDataEnemy();

                    // Enable targeting depending on skill
                    yield return new WaitUntil(() => activeSkill != -1);

                    UpdateTargetButtons();

                    // Wait until the player selects a valid target
                    yield return new WaitUntil(() => turn == true);

                    // Reset turn flag
                    turn = false;
                    skillAccessible = false;

                    // Refresh enemy status
                    if (!Benj.alive)
                    {
                        Benj.health = 0;
                        FillDataEnemy();
                        Debug.Log("Enemy defeated!");
                        break; // Exit inner loop → goes to end check
                    }

                    UpdateCooldowns();
                    // Update actor’s entry in combat list
                    combat[i] = actor;
                }
                // ---------- ENEMY TURN ----------
                else
                {
                    Debug.Log("Enemy turn");

                    // Add a brief delay to simulate thinking
                    yield return new WaitForSeconds(1f);

                    // Enemy attacks the lowest-position living ally
                    int targetIndex = GetTargetIndex();
                    if (targetIndex != -1)
                    {
                        Character target = combat[targetIndex];
                        double damage = Benj.attack * 0.10; // simple flat attack damage
                        target.health -= damage;


                        if (target.health <= 0)
                        {
                            target.health = 0;
                            target.alive = false;

                            for (int j = 0; j<CharacterData.party.Count; j++)
                            {
                                if (target.id == CharacterData.party[j].id)
                                {
                                    Character corpse = CharacterData.party[j];
                                    corpse.alive = false;
                                    CharacterData.party[j] = corpse;
                                }
                            }
                            switch (targetIndex)
                            {
                                case 0:
                                    Player.gameObject.SetActive(false); 
                                    break;
                                case 1:
                                    Player2.gameObject.SetActive(false); 
                                    break;
                                case 2:
                                    Player3.gameObject.SetActive(false);
                                    break;
                                case 3:
                                    Player4.gameObject.SetActive(false);
                                    break;
                            }
                        }

                        combat[targetIndex] = target;
                    }

                    FillData(actor);
                    FillDataEnemy();

                    // small pause between turns
                    yield return new WaitForSeconds(0.5f);
                }

                // ---------- CHECK COMBAT END ----------
                if (!PartyAlive() || !Benj.alive)
                    break;

                activeSkill = -1;
                // brief delay before next turn
                yield return null;
            }
        }

        Debug.Log("Combat ended");
        End();
    }

    public void End()
    {
        MainCombat.SetActive(false);
        EndMenu.SetActive(true);
        if (PartyAlive())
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
        CharacterData.charactersAvailable = 3;
        List<Character> dead = new List<Character>();

        for (int i = 0; i < CharacterData.party.Count; i++)
        {
            if (!CharacterData.party[i].alive)
            {
                dead.Add(CharacterData.party[i]);
            }
            else
            {
                Character survivor = CharacterData.party[i];
                survivor.level += 1;
                CharacterData.party[i] = survivor;
            }
        }

        foreach (Character c in dead)
        {
            CharacterData.graveyard.Add(c);
            CharacterData.party.Remove(c);
        }

        SceneManager.LoadScene("SampleScene");
    }
}

