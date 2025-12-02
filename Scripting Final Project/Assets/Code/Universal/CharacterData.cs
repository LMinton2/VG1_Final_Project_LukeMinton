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
        new Skill(0, "w1", CharacterClass.Warrior, 0, 0, 0.5, true, true, 0, 35, 0, 0, false, -1, 0, 0, 0),
        new Skill(1, "w2", CharacterClass.Warrior, 2, 0, 0.75, true, true, 0, 50, 0, 0, false, -1, 0, 0, 0),
        new Skill(2, "w3", CharacterClass.Warrior, 3, 0, 1.0, true, true, 0, 70, 0, 0, false, -1, 0, 0, 0)
    };
    public static List<Skill> knightSkills = new List<Skill>
    {
        new Skill(0, "k1", CharacterClass.Knight, 0, 0, 0.5, true, false, -1, 0, 0, 0, false, -1, 0, 0, 0),
        new Skill(1, "k2", CharacterClass.Knight, 2, 0, 0.75, true, false, -1, 0, 0, 0, false, -1, 0, 0, 0),
        new Skill(2, "k3", CharacterClass.Knight, 4, 0, 1.0, true, true, 0, 25, 0, 0, false, -1, 0, 0, 0)
    };
    public static List<Skill> rangerSkills = new List<Skill>
    {
        new Skill(0, "r1", CharacterClass.Ranger, 0, 0, 0.5, true, false, -1, 0, 0, 0, false, -1, 0, 0, 0),
        new Skill(1, "r2", CharacterClass.Ranger, 3, 0, 0.75, true, false, -1, 0, 0, 0, true, 3, 0.25, 2, 0),
        new Skill(2, "r3", CharacterClass.Ranger, 5, 0, 1.0, true, false, -1, 0, 0, 0, true, 2, 0.5, 3, 0)
    };
    public static List<Skill> mageSkills = new List<Skill>
    {
        new Skill(0, "m1", CharacterClass.Mage, 0, 0, 0.5, true, false, -1, 0, 0, 0, false, -1, 0, 0, 0),
        new Skill(1, "m2", CharacterClass.Mage, 2, 0, 0.75, true, false, -1, 0, 0, 0, true, 1, 0.25, 2, 0),
        new Skill(2, "m3", CharacterClass.Mage, 4, 0, 1.0, true, true, 1, 0.5, 3, 0, false, -1, 0, 0, 0)
    };
    public static List<Skill> thiefSkills = new List<Skill>
    {
        new Skill(0, "t1", CharacterClass.Thief, 0, 0, 0.5, true, false, -1, 0, 0, 0, false, -1, 0, 0, 0),
        new Skill(1, "t2", CharacterClass.Thief, 2, 0, 0.75, true, true, 4, 0.15, 2, 0, false, -1, 0, 0, 0),
        new Skill(2, "t3", CharacterClass.Thief, 3, 0, 1.0, true, true, 3, 0.2, 3, 0, false, -1, 0, 0, 0)
    };
    public static List<Skill> clericSkills = new List<Skill>
    {
        new Skill(0, "c1", CharacterClass.Cleric, 0, 0, 0.5, true, false, -1, 0, 0, 0, true, 1, 0.1, 2, 0),
        new Skill(1, "c2", CharacterClass.Cleric, 2, 0, 0.75, false, false, -1, 0, 0, 0, false, -1, 0, 0, 0),
        new Skill(2, "c3", CharacterClass.Cleric, 3, 0, 1.0, false, false, -1, 0, 0, 0, false, -1, 0, 0, 0)
    };

    public static List<List<Skill>> ListofSkillLists = new List<List<Skill>> {
        warriorSkills, knightSkills, rangerSkills, mageSkills, thiefSkills, clericSkills
    };
    //ask about how to give skills different attributes
    //maybe make structs?
    //this would allow me to add special methods to it, controlling itself

    public static Dictionary<int, List<Skill>> SkillsByClass = new Dictionary<int, List<Skill>>();

    public static Dictionary<string, string> SkillDescriptions = new Dictionary<string, string>()
    {
        { "w1", "w1 description" },
        { "w2", "w2 description" },
        { "w3", "w3 description" },

        { "k1", "k1 description" },
        { "k2", "k2 description" },
        { "k3", "k3 description" },

        { "r1", "r1 description" },
        { "r2", "r2 description" },
        { "r3", "r3 description" },

        { "m1", "m1 description" },
        { "m2", "m2 description" },
        { "m3", "m3 description" },

        { "t1", "t1 description" },
        { "t2", "t2 description" },
        { "t3", "t3 description" },

        { "c1", "c1 description" },
        { "c2", "c2 description" },
        { "c3", "c3 description" },
    };

}