using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;

public enum CharacterClass
{
    Warrior, Knight, Ranger, Mage, Thief, Cleric, Enemy //This is a comma separated list that works similarly to a bool
}

public struct ActiveBuff
{
    public int statIndex;
    public double amount;
    public int turnsLeft;
}


public struct Character
{
    public int id;
    public int position; //use for party position, combat, etc.
    public int spriteID;
    public string name;
    public CharacterClass characterclass; //determines active skills
    public int level;
    public bool alive; //determine if actionable or if stuck in graveyard
                       //insert the various stats
    public double health;
    //public int defense;
    public double attack;
    public double accuracy;
    public double dodge;
    public double crit;
    public double speed;
    public int turnOrder;
    public List<ActiveBuff> activeBuffs;
    public List<ActiveBuff> activeDebuffs;

    //public List<string> positiveAttributes; //acquired positive attributes
    //public List<string> negativeAttributes; //acquired negative attributes

    public Character(int newid, int newposition, int newspriteID, string newname, CharacterClass newcharacterclass, int newlevel, bool newalive,
        double newhealth, double newattack, double newaccuracy, double newdodge, double newcrit, double newspeed, int neworder, 
        List<ActiveBuff> newactivebuffs, List<ActiveBuff> newactivedebuffs)
    {
        id = newid;
        position = newposition;
        spriteID = newspriteID;
        name = newname;
        characterclass = newcharacterclass;
        level = newlevel;
        alive = newalive;
        health = newhealth;
        attack = newattack;
        accuracy = newaccuracy;
        dodge = newdodge;
        crit = newcrit;
        speed = newspeed;
        turnOrder = neworder;
        activeBuffs = newactivebuffs;
        activeDebuffs = newactivedebuffs;
    }
}

public struct Skill
{
    public int skillID;
    public string name;
    public CharacterClass characterclass;
    public int cooldown;
    public int cooldownCounter;
    public double damageMult;
    public bool targetEnemy;
    public bool buff;
    public int statBuffed;
    public double buffAmount;
    public int buffCooldown;
    public int buffCooldownCounter;
    public bool debuff;
    public int statDebuffed;
    public double debuffAmount;
    public int debuffCooldown;
    public int debuffCooldownCounter;

    public Skill(int id, string newname, CharacterClass newcharacterclass, int newcooldown, int newcooldownCounter, double newdamageMult, bool newtargetEnemy,
        bool newbuff, int newstatBuffed, double newbuffamount, int newbuffcooldown, int newbuffcooldowncounter, bool newdebuff, int newstatDebuffed, 
        double newdebuffamount, int newdebuffcooldown, int newdebuffcooldowncounter)
    {
        skillID = id;
        name = newname;
        characterclass = newcharacterclass;
        cooldown = newcooldown;
        cooldownCounter = newcooldownCounter;
        damageMult = newdamageMult;
        targetEnemy = newtargetEnemy;
        buff = newbuff;
        statBuffed = newstatBuffed;
        buffAmount = newbuffamount;
        buffCooldown = newbuffcooldown;
        buffCooldownCounter = newbuffcooldowncounter;
        debuff = newdebuff;
        statDebuffed = newstatDebuffed;
        debuffAmount = newdebuffamount;
        debuffCooldown = newdebuffcooldown;
        debuffCooldownCounter = newdebuffcooldowncounter;
    }
}




//declare skills based on party class here
public static class CharacterData
{
    public static Character activeCharacter;

    public static bool boss1 = false;
    public static bool boss2 = false;
    public static bool boss3 = false;

    public static int currentID = 0;
    public static int charactersAvailable = 3;

    public static List<double> healthMult = new List<double> {1.0, 1.3, 0.9, 0.8, 0.8, 1.1};
    public static List<double> attackMult = new List<double> {1.1, 0.8, 1.2, 1.0, 1.3, 0.8};
    public static List<double> accuracyMult = new List<double> {0.25, 0.2, 0.5, 0.25, 0.4, 0.25}; //dodge-accuracy = chance to miss
    public static List<double> dodgeMult = new List<double> {0.15, 0.1, 0.2, 0.1, 0.25, 0.15};
    public static List<double> critMult = new List<double> {0.15, 0.1, 0.2, 0.1, 0.25, 0.1};
    public static List<int> speedByClass = new List<int> {100, 90, 105, 95, 115, 93};


    //determine stats through class type multiplied by level
    //possible item implementation later, but keep it simple for now


    public static List<Character> party = new List<Character>(); //will need to add a menu to iterate through list and pull information
    public static List<Character> storage = new List<Character>(); //need to figure out the transferring of items from list to list
    //odds are will need to make a hidden unique id for simplicity, then make party position separate
    public static List<Character> graveyard = new List<Character>();

    public static List<Skill> warriorSkills = new List<Skill>
    {
        new Skill(0, "Slice", CharacterClass.Warrior, 0, 0, 0.5, true, true, 0, 35, 0, 0, false, -1, 0, 0, 0),
        new Skill(1, "Rend", CharacterClass.Warrior, 2, 0, 0.75, true, true, 0, 50, 0, 0, false, -1, 0, 0, 0),
        new Skill(2, "Cleave", CharacterClass.Warrior, 3, 0, 1.0, true, true, 0, 70, 0, 0, false, -1, 0, 0, 0)
    };
    public static List<Skill> knightSkills = new List<Skill>
    {
        new Skill(0, "Swing", CharacterClass.Knight, 0, 0, 0.5, true, false, -1, 0, 0, 0, false, -1, 0, 0, 0),
        new Skill(1, "Bash", CharacterClass.Knight, 2, 0, 0.75, true, false, -1, 0, 0, 0, false, -1, 0, 0, 0),
        new Skill(2, "Bolster", CharacterClass.Knight, 4, 0, 1.0, true, true, 0, 25, 0, 0, false, -1, 0, 0, 0)
    };
    public static List<Skill> rangerSkills = new List<Skill>
    {
        new Skill(0, "Snipe", CharacterClass.Ranger, 0, 0, 0.5, true, false, -1, 0, 0, 0, false, -1, 0, 0, 0),
        new Skill(1, "Binding Shot", CharacterClass.Ranger, 3, 0, 0.75, true, false, -1, 0, 0, 0, true, 3, 0.25, 2, 0),
        new Skill(2, "Discombobulate", CharacterClass.Ranger, 5, 0, 1.0, true, false, -1, 0, 0, 0, true, 2, 0.5, 3, 0)
    };
    public static List<Skill> mageSkills = new List<Skill>
    {
        new Skill(0, "Spark Bolt", CharacterClass.Mage, 0, 0, 0.5, true, false, -1, 0, 0, 0, false, -1, 0, 0, 0),
        new Skill(1, "Magic Missile", CharacterClass.Mage, 2, 0, 0.75, true, false, -1, 0, 0, 0, true, 1, 0.25, 2, 0),
        new Skill(2, "Arcane Storm", CharacterClass.Mage, 4, 0, 1.0, true, true, 1, 0.5, 3, 0, false, -1, 0, 0, 0)
    };
    public static List<Skill> thiefSkills = new List<Skill>
    {
        new Skill(0, "Stab", CharacterClass.Thief, 0, 0, 0.5, true, false, -1, 0, 0, 0, false, -1, 0, 0, 0),
        new Skill(1, "Vital Strike", CharacterClass.Thief, 2, 0, 0.75, true, true, 4, 0.15, 2, 0, false, -1, 0, 0, 0),
        new Skill(2, "Shadow Blade", CharacterClass.Thief, 3, 0, 1.0, true, true, 3, 0.2, 3, 0, false, -1, 0, 0, 0)
    };
    public static List<Skill> clericSkills = new List<Skill>
    {
        new Skill(0, "Smite", CharacterClass.Cleric, 0, 0, 0.5, true, false, -1, 0, 0, 0, true, 1, 0.1, 2, 0),
        new Skill(1, "Redemption", CharacterClass.Cleric, 2, 0, 0.75, false, false, -1, 0, 0, 0, false, -1, 0, 0, 0),
        new Skill(2, "Divine Intervention", CharacterClass.Cleric, 3, 0, 1.0, false, false, -1, 0, 0, 0, false, -1, 0, 0, 0)
    };

    public static List<List<Skill>> ListofSkillLists = new List<List<Skill>> {
        warriorSkills, knightSkills, rangerSkills, mageSkills, thiefSkills, clericSkills
    };

    public static Dictionary<int, List<Skill>> SkillsByClass = new Dictionary<int, List<Skill>>();

    public static Dictionary<string, string> SkillDescriptions = new Dictionary<string, string>()
    {
        { "Slice", "Attacks with a sharpened blade, healing for a small amount" },
        { "Rend", "Strikes the target, restoring a moderate amount of health" },
        { "Cleave", "Swings blade visciously, restoring a large amount of health" },

        { "Swing", "Strikes with a sword" },
        { "Bash", "Performs a more powerful strike" },
        { "Bolster", "Attacks the oponent while recovering some health" },

        { "Snipe", "Fires an arrow at the target" },
        { "Binding Shot", "Aims with great precision, decreasing the target's ability to dodge" },
        { "Discombobulate", "Strikes a decisive blow, confusing the target and decreasing its accuracy" },

        { "Spark Bolt", "Fires off a stream of mana at the target" },
        { "Magic Missile", "Strikes the oponent with a powerful spell, decreasing its attack" },
        { "Arcane Storm", "Unleashes a wave of arcane energy, increasing the user's attack" },

        { "Stab", "Stabs the enemy with a razor-sharp blade" },
        { "Vital Strike", "Strikes the oponent with great precision, increasing the user's critical chance" },
        { "Shadow Blade", "Embraces the shadows to attack the opponent, increasing dodge chance" },

        { "Smite", "Attacks the foe with holy energy, decreasing its attack" },
        { "Redemption", "Calls upon divine power to heal an ally for a moderate amount" },
        { "Divine Intervention", "Channels the power of the Goddess to heal an ally for a large amount" },
    };

}