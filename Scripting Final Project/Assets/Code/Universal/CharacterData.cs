using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;

public enum CharacterClass
{
    Warrior, Knight, Ranger, Mage, Thief, Cleric, Enemy //This is a comma separated list that works similarly to a bool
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
    public int health;
    //public int defense;
    public int attack;
    public int accuracy;
    public int dodge;
    public int crit;
    public int speed;
    public int turnOrder;

    //public List<string> positiveAttributes; //acquired positive attributes
    //public List<string> negativeAttributes; //acquired negative attributes

    public Character(int newid, int newposition, int newspriteID, string newname, CharacterClass newcharacterclass, int newlevel, bool newalive,
        int newhealth, int newattack, int newaccuracy, int newdodge, int newcrit, int newspeed, int neworder)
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
    }
}

/*
public struct Enemy
{
    public int spriteID;
    public string name;
    public int health;
    public int attack;
    public int accuracy;
    public int dodge;
    public int crit;
    public int speed;
    public int turnOrder;


    public Enemy(int newspriteID, string newname, int newhealth, int newattack, int newaccuracy, int newdodge, int newcrit, int newspeed, int neworder)
    {
        spriteID = newspriteID;
        name = newname;
        health = newhealth;
        attack = newattack;
        accuracy = newaccuracy;
        dodge = newdodge;
        crit = newcrit;
        speed = newspeed;
        turnOrder = neworder;
    }
}*/

//declare skills based on party class here
public static class CharacterData
{
    public static int currentID = 0;

        
    //determine stats through class type multiplied by level
    //possible item implementation later, but keep it simple for now


    public static List<Character> party = new List<Character>(); //will need to add a menu to iterate through list and pull information
    public static List<Character> storage = new List<Character>(); //need to figure out the transferring of items from list to list
    //odds are will need to make a hidden unique id for simplicity, then make party position separate
    
    
    public static List<double> warriorSkills = new List<double> {0.25, 0.5, 0.75}; //change to multipliers when the time comes

}