using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class CombatMenu3 : MonoBehaviour
{
    public static CombatMenu3 instance;

    public TextMeshProUGUI CharacterStats;
    public TextMeshProUGUI EnemyStats;

    public Button Player;
    public Button Player2;
    public Button Player3;
    public Button Player4;
    public Button Enemy;

    public GameObject HB;
    public GameObject HB2;
    public GameObject HB3;
    public GameObject HB4;

    public Image Health;
    public Image Health2;
    public Image Health3;
    public Image Health4;
    public Image BenjHealth;

    public GameObject Arrow;
    public GameObject Arrow2;
    public GameObject Arrow3;
    public GameObject Arrow4;
    public GameObject ArrowBenj;

    public Button Skill1;
    public Button Skill2;
    public Button Skill3;

    public Sprite WarriorS1;
    public Sprite WarriorS2;
    public Sprite WarriorS3;
    public Sprite KnightS1;
    public Sprite KnightS2;
    public Sprite KnightS3;
    public Sprite RangerS1;
    public Sprite RangerS2;
    public Sprite RangerS3;
    public Sprite MageS1;
    public Sprite MageS2;
    public Sprite MageS3;
    public Sprite ThiefS1;
    public Sprite ThiefS2;
    public Sprite ThiefS3;
    public Sprite ClericS1;
    public Sprite ClericS2;
    public Sprite ClericS3;

    public GameObject MainCombat;
    public GameObject EndMenu;
    public TextMeshProUGUI EndText;

    public bool turn;
    public bool skillAccessible;
    public List<Character> combat = new List<Character>();

    public Character actor;
    public int actorID;

    public uint seed;
    public Unity.Mathematics.Random rng;

    int activeSkill = -1;

    Character Benj = new Character(-1, 8, 1, "Rocky", CharacterClass.Enemy, 2, true, 3500, 200, 0.15, 0.15, 0.15, 100, 0, new List<ActiveBuff>(), new List<ActiveBuff>());

    void Awake()
    {
        seed = (uint)System.Environment.TickCount;
        rng = new Unity.Mathematics.Random(seed);

        instance = this;

        FillDataEnemy();

        EndMenu.SetActive(false);
        Player.gameObject.SetActive(false);
        HB.gameObject.SetActive(false);
        Player2.gameObject.SetActive(false);
        HB2.gameObject.SetActive(false);
        Player3.gameObject.SetActive(false);
        HB3.gameObject.SetActive(false);
        Player4.gameObject.SetActive(false);
        HB4.gameObject.SetActive(false);

        turn = false;
        skillAccessible = false;

        UpdateCast();

        combat = combat.OrderByDescending(c => c.speed).ToList();

        StartCoroutine(CombatStart());
    }

    public void UpdateCast()
    {
        for (int i = 0; i < CharacterData.party.Count; i++)
        {
            // Reset cooldowns
            for (int j = 0; j < 3; j++)
            {
                Skill temp = CharacterData.SkillsByClass[CharacterData.party[i].id][j];
                temp.cooldownCounter = 0;
                CharacterData.SkillsByClass[CharacterData.party[i].id][j] = temp;
            }
            combat.Add(CharacterData.party[i]);
        }

        if (CharacterData.party.Count > 0)
        {
            Player.gameObject.SetActive(true);
            HB.gameObject.SetActive(true);
        }
        if (CharacterData.party.Count > 1)
        {
            Player2.gameObject.SetActive(true);
            HB2.gameObject.SetActive(true);
        }
        if (CharacterData.party.Count > 2)
        {
            Player3.gameObject.SetActive(true);
            HB3.gameObject.SetActive(true);
        }
        if (CharacterData.party.Count > 3)
        {
            Player4.gameObject.SetActive(true);
            HB4.gameObject.SetActive(true);
        }

        // Scale stats based on level
        for (int i = 0; i < combat.Count; i++)
        {
            Character temp = combat[i];
            temp.attack *= (100 + ((temp.level - 1) * 10));
            temp.health *= (100 + ((temp.level - 1) * 10));
            combat[i] = temp;
        }

        combat.Add(Benj);
    }

    public void FillData(Character actor)
    {
        UpdateHealth();
        if (actor.characterclass != CharacterClass.Enemy)
        {
            CharacterStats.text =
                actor.name
                + "\n " + actor.characterclass.ToString()
                + "\n Level: " + actor.level.ToString()
                + "\n Health: " + actor.health.ToString()
                + "\n Attack: " + actor.attack.ToString()
                + "\n Accuracy: " + (actor.accuracy * 100).ToString() + "%"
                + "\n Crit: " + (actor.crit * 100).ToString() + "%"
                + "\n Dodge: " + (actor.dodge * 100).ToString() + "%"
                + "\n Speed: " + actor.speed.ToString();
        }

        if (actor.characterclass == CharacterClass.Warrior)
        {
            Skill1.image.sprite = WarriorS1;
            Skill2.image.sprite = WarriorS2;
            Skill3.image.sprite = WarriorS3;
        }
        if (actor.characterclass == CharacterClass.Knight)
        {
            Skill1.image.sprite = KnightS1;
            Skill2.image.sprite = KnightS2;
            Skill3.image.sprite = KnightS3;
        }
        if (actor.characterclass == CharacterClass.Mage)
        {
            Skill1.image.sprite = MageS1;
            Skill2.image.sprite = MageS2;
            Skill3.image.sprite = MageS3;
        }
        if (actor.characterclass == CharacterClass.Ranger)
        {
            Skill1.image.sprite = RangerS1;
            Skill2.image.sprite = RangerS2;
            Skill3.image.sprite = RangerS3;
        }
        if (actor.characterclass == CharacterClass.Thief)
        {
            Skill1.image.sprite = ThiefS1;
            Skill2.image.sprite = ThiefS2;
            Skill3.image.sprite = ThiefS3;
        }
        if (actor.characterclass == CharacterClass.Cleric)
        {
            Skill1.image.sprite = ClericS1;
            Skill2.image.sprite = ClericS2;
            Skill3.image.sprite = ClericS3;
        }
    }

    public void FillDataEnemy()
    {
        UpdateHealth();
        EnemyStats.text =
            Benj.name
            + "\n " + Benj.characterclass.ToString()
            + "\n Level: " + Benj.level.ToString()
            + "\n Health: " + Benj.health.ToString()
            + "\n Attack: " + Benj.attack.ToString()
            + "\n Accuracy: " + (Benj.accuracy * 100).ToString() + "%"
            + "\n Crit: " + (Benj.crit * 100).ToString() + "%"
            + "\n Dodge: " + (Benj.dodge * 100).ToString() + "%"
            + "\n Speed: " + Benj.speed.ToString();
    }

    public void UpdateHealth()
    {
        for (int i = 0; i < combat.Count; i++)
        {
            if (CharacterData.party.Count > 0)
            {
                if (combat[i].id == CharacterData.party[0].id)
                {
                    Health.fillAmount = (float)(combat[i].health / (CharacterData.party[0].health * (100 + ((CharacterData.party[0].level - 1) * 10))));
                }
            }
            if (CharacterData.party.Count > 1)
            {
                if (combat[i].id == CharacterData.party[1].id)
                {
                    Health2.fillAmount = (float)(combat[i].health / (CharacterData.party[1].health * (100 + ((CharacterData.party[1].level - 1) * 10))));
                }
            }
            if (CharacterData.party.Count > 2)
            {
                if (combat[i].id == CharacterData.party[2].id)
                {
                    Health3.fillAmount = (float)(combat[i].health / (CharacterData.party[2].health * (100 + ((CharacterData.party[2].level - 1) * 10))));
                }
            }
            if (CharacterData.party.Count > 3)
            {
                if (combat[i].id == CharacterData.party[3].id)
                {
                    Health4.fillAmount = (float)(combat[i].health / (CharacterData.party[3].health * (100 + ((CharacterData.party[3].level - 1) * 10))));
                }
            }

            if (combat[i].id == Benj.id)
            {
                BenjHealth.fillAmount = (float)(Benj.health / 3500);
            }
        }
    }

    public void SetActiveSkill1() { if (skillAccessible) { activeSkill = 0; UpdateTargetButtons(); } }
    public void SetActiveSkill2() { if (skillAccessible && CharacterData.SkillsByClass[actor.id][1].cooldownCounter == 0) { activeSkill = 1; UpdateTargetButtons(); } }
    public void SetActiveSkill3() { if (skillAccessible && CharacterData.SkillsByClass[actor.id][2].cooldownCounter == 0) { activeSkill = 2; UpdateTargetButtons(); } }

    public void UpdateTargetButtons()
    {
        Enemy.interactable = Player.interactable = Player2.interactable = Player3.interactable = Player4.interactable = false;
        Arrow.SetActive(false);
        Arrow2.SetActive(false);
        Arrow3.SetActive(false);
        Arrow4.SetActive(false);
        ArrowBenj.SetActive(false);

        Skill currentSkill = CharacterData.SkillsByClass[actor.id][activeSkill];
        if (currentSkill.targetEnemy)
        {
            Enemy.interactable = true;
            ArrowBenj.SetActive(true);
        }
        else
        {
            if (Player.gameObject.activeSelf)
            {
                Player.interactable = true;
                Arrow.SetActive(true);
            }
            if (Player2.gameObject.activeSelf)
            {
                Player2.interactable = true;
                Arrow2.SetActive(true);
            }
            if (Player3.gameObject.activeSelf)
            {
                Player3.interactable = true;
                Arrow3.SetActive(true);
            }
            if (Player4.gameObject.activeSelf)
            {
                Player4.interactable = true;
                Arrow4.SetActive(true);
            }
        }
    }

    void SkillEffects(Skill skill, int actorIndex)
    {
        Character c = combat[actorIndex];

        if (skill.buff)
        {
            if (skill.statBuffed == 0)
            {
                c.health += skill.buffAmount * (c.attack * c.level);
                if (c.health > CharacterData.healthMult[(int)c.characterclass] * 100) c.health = CharacterData.healthMult[(int)c.characterclass] * 100;
            }
            else
            {
                ActiveBuff buff = new ActiveBuff { statIndex = skill.statBuffed, amount = skill.buffAmount, turnsLeft = skill.buffCooldown };
                c.activeBuffs.Add(buff);

                switch (buff.statIndex)
                {
                    case 1: c.attack += buff.amount * 100; break;
                    case 2: c.accuracy += buff.amount; break;
                    case 3: c.dodge += buff.amount; break;
                    case 4: c.crit += buff.amount; break;
                }
            }
        }

        if (skill.debuff)
        {
            ActiveBuff debuff = new ActiveBuff { statIndex = skill.statDebuffed, amount = skill.debuffAmount, turnsLeft = skill.debuffCooldown };
            Benj.activeDebuffs.Add(debuff);

            switch (debuff.statIndex)
            {
                case 1: Benj.attack -= debuff.amount * 100; break;
                case 2: Benj.accuracy -= debuff.amount; break;
                case 3: Benj.dodge -= debuff.amount; break;
                case 4: Benj.crit -= debuff.amount; break;
            }

            int benjIndex = combat.FindIndex(c => c.characterclass == CharacterClass.Enemy);
            if (benjIndex != -1) combat[benjIndex] = Benj;
        }

        combat[actorIndex] = c;
    }

    public void TargetSelected(int targetIndex)
    {
        int actorIndex = combat.FindIndex(ch => ch.id == actor.id);
        Skill skill = CharacterData.SkillsByClass[actor.id][activeSkill];

        SkillEffects(skill, actorIndex);
        actor = combat[actorIndex];

        if (skill.targetEnemy)
        {
            double damage = skill.damageMult * actor.attack;
            double dodgeChance = Benj.dodge - actor.accuracy;

            if (rng.NextDouble() < dodgeChance) damage /= 2;
            if (rng.NextDouble() < actor.crit) damage *= 2;

            Benj.health -= damage;
            if (Benj.health <= 0) { Benj.health = 0; Benj.alive = false; }

            int benjIndex = combat.FindIndex(c => c.characterclass == CharacterClass.Enemy);
            if (benjIndex != -1) combat[benjIndex] = Benj;
        }
        else
        {
            if (targetIndex < CharacterData.party.Count)
            {
                for (int i = 0; i < combat.Count; i++)
                {
                    Character target = combat[i];
                    if (target.position == targetIndex)
                    {
                        double heal = skill.damageMult * actor.attack;
                        target.health += heal;
                        if (target.health > CharacterData.healthMult[(int)target.characterclass] * 100) target.health = CharacterData.healthMult[(int)target.characterclass] * 100;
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

        Enemy.interactable = Player.interactable = Player2.interactable = Player3.interactable = Player4.interactable = false;
        Arrow.SetActive(false);
        Arrow2.SetActive(false);
        Arrow3.SetActive(false);
        Arrow4.SetActive(false);
        ArrowBenj.SetActive(false);

        FillData(actor);
        FillDataEnemy();

        if (actor.id == CharacterData.party[0].id)
        {
            Player.GetComponent<C1>().AttackAnim();
        }
        else if (actor.id == CharacterData.party[1].id)
        {
            Player2.GetComponent<C2>().AttackAnim();
        }
        else if (actor.id == CharacterData.party[2].id)
        {
            Player3.GetComponent<C3>().AttackAnim();
        }
        else if (actor.id == CharacterData.party[3].id)
        {
            Player4.GetComponent<C4>().AttackAnim();
        }


        turn = true;
    }

    void IterateBuffCooldowns()
    {
        for (int i = 0; i < combat.Count; i++)
        {
            Character c = combat[i];
            if (c.id == actor.id)
            {
                for (int j = c.activeBuffs.Count - 1; j >= 0; j--)
                {
                    var buff = c.activeBuffs[j];
                    buff.turnsLeft--;
                    if (buff.turnsLeft <= 0)
                    {
                        switch (buff.statIndex)
                        {
                            case 1: c.attack -= buff.amount * 100; break;
                            case 2: c.accuracy -= buff.amount; break;
                            case 3: c.dodge -= buff.amount; break;
                            case 4: c.crit -= buff.amount; break;
                        }
                        c.activeBuffs.RemoveAt(j);
                    }
                    else c.activeBuffs[j] = buff;
                }
            }
            combat[i] = c;
            if (actor.id == c.id) actor = c;
        }
    }

    void IterateDebuffCooldowns()
    {
        for (int i = 0; i < combat.Count; i++)
        {
            Character c = combat[i];
            if (c.id == actor.id)
            {
                for (int j = c.activeDebuffs.Count - 1; j >= 0; j--)
                {
                    var debuff = c.activeDebuffs[j];
                    debuff.turnsLeft--;
                    if (debuff.turnsLeft <= 0)
                    {
                        switch (debuff.statIndex)
                        {
                            case 1: c.attack += debuff.amount * 100; break;
                            case 2: c.accuracy += debuff.amount; break;
                            case 3: c.dodge += debuff.amount; break;
                            case 4: c.crit += debuff.amount; break;
                        }
                        c.activeDebuffs.RemoveAt(j);
                    }
                    else c.activeDebuffs[j] = debuff;
                }

                if (c.characterclass == CharacterClass.Enemy)
                {
                    Benj = c;
                    int benjIndex = combat.FindIndex(ch => ch.characterclass == CharacterClass.Enemy);
                    if (benjIndex != -1) combat[benjIndex] = Benj;
                }
                else combat[i] = c;
            }
        }
    }

    void CheckCooldownButtons()
    {
        Skill1.interactable = CharacterData.SkillsByClass[actor.id][0].cooldownCounter <= 0;
        Skill2.interactable = CharacterData.SkillsByClass[actor.id][1].cooldownCounter <= 0;
        Skill3.interactable = CharacterData.SkillsByClass[actor.id][2].cooldownCounter <= 0;
    }

    void UpdateCooldowns()
    {
        for (int i = 0; i < 3; i++)
        {
            Skill temp = CharacterData.SkillsByClass[actor.id][i];
            temp.cooldownCounter = Mathf.Max(0, temp.cooldownCounter - 1);
            CharacterData.SkillsByClass[actor.id][i] = temp;
        }
    }

    int GetTargetIndex()
    {
        int index = -1;
        int minPos = int.MaxValue;
        for (int i = 0; i < combat.Count; i++)
        {
            if (combat[i].characterclass != CharacterClass.Enemy && combat[i].alive && combat[i].position < minPos)
            {
                minPos = combat[i].position;
                index = i;
            }
        }
        return index;
    }

    public bool PartyAlive()
    {
        return CharacterData.party.Exists(ch => ch.alive);
    }

    IEnumerator CombatStart()
    {
        while (PartyAlive() && Benj.alive)
        {
            for (int i = 0; i < combat.Count; i++)
            {
                actor = combat[i];
                CharacterData.activeCharacter = actor;
                if (!actor.alive) continue;

                // ----- PLAYER TURN -----
                if (actor.characterclass != CharacterClass.Enemy)
                {
                    skillAccessible = true;
                    CheckCooldownButtons();
                    FillData(actor);
                    FillDataEnemy();

                    yield return new WaitUntil(() => activeSkill != -1);
                    UpdateTargetButtons();
                    yield return new WaitUntil(() => turn == true);

                    turn = false;
                    skillAccessible = false;

                    if (!Benj.alive)
                    {
                        Benj.health = 0;
                        FillDataEnemy();
                        break;
                    }

                    UpdateCooldowns();
                    IterateBuffCooldowns();
                    IterateDebuffCooldowns();
                    FillData(actor);
                    FillDataEnemy();

                    combat[i] = actor;
                }
                // ----- ENEMY TURN -----
                else
                {
                    yield return new WaitForSeconds(1f);

                    int targetIndex = GetTargetIndex();
                    if (targetIndex != -1)
                    {
                        Character target = combat[targetIndex];
                        double damage = Benj.attack * 0.10;
                        double dodgeChance = target.dodge - Benj.accuracy;

                        if (rng.NextDouble() < dodgeChance) damage /= 2;
                        if (rng.NextDouble() < Benj.crit) damage *= 2;

                        target.health -= damage;
                        if (target.health <= 0)
                        {
                            target.health = 0;
                            target.alive = false;

                            for (int j = 0; j < CharacterData.party.Count; j++)
                                if (CharacterData.party[j].id == target.id)
                                {
                                    Character corpse = CharacterData.party[j];
                                    corpse.alive = false;
                                    CharacterData.party[j] = corpse;
                                }

                            int pos = combat[targetIndex].position;
                            switch (pos)
                            {
                                case 0: Player.gameObject.SetActive(false); break;
                                case 1: Player2.gameObject.SetActive(false); break;
                                case 2: Player3.gameObject.SetActive(false); break;
                                case 3: Player4.gameObject.SetActive(false); break;
                            }
                        }
                        combat[targetIndex] = target;
                        Enemy.GetComponent<E1>().AttackAnim();
                    }

                    IterateBuffCooldowns();
                    IterateDebuffCooldowns();

                    FillData(actor);
                    FillDataEnemy();

                    yield return new WaitForSeconds(0.5f);
                }

                if (!PartyAlive() || !Benj.alive) break;
                activeSkill = -1;
                yield return null;
            }
        }

        End();
    }

    public void End()
    {
        MainCombat.SetActive(false);
        EndMenu.SetActive(true);
        EndText.text = PartyAlive() ? "Victory" : "Defeat";
    }

    public void Return()
    {
        if (!Benj.alive)
        {
            CharacterData.boss3 = true;
        }
        CharacterData.charactersAvailable = 3;

        List<Character> dead = new List<Character>();
        for (int i = 0; i < CharacterData.party.Count; i++)
        {
            if (!CharacterData.party[i].alive) dead.Add(CharacterData.party[i]);
            else
            {
                Character survivor = CharacterData.party[i];
                survivor.level++;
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
