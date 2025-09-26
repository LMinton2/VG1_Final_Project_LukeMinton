using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterData : MonoBehaviour
{
    public static CharacterData instance;

    enum CharacterClass
    {
        Warrior, Knight, Ranger, Mage, Thief, Support //This is a comma separated list that works similarly to a bool
    }

    //determine stats through class type multiplied by level
    //possible item implementation later, but keep it simple for now

    void Awake()
    {
        instance = this;
        
    }
    struct Character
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

        //public List<string> positiveAttributes; //acquired positive attributes
        //public List<string> negativeAttributes; //acquired negative attributes

        public Character(int newid, int newposition, int newspriteID, string newname, CharacterClass newcharacterclass, int newlevel, bool newalive,
            int newhealth, int newattack, int newaccuracy, int newdodge, int newcrit, int newspeed)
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
        }
    }


    List<Character> party = new List<Character>(); //will need to add a menu to iterate through list and pull information
    List<Character> storage = new List<Character>(); //need to figure out the transferring of items from list to list
    //odds are will need to make a hidden unique id for simplicity, then make party position separate

    private void Start()
    {
        Character test = new Character(1, 1, 0, "Test", CharacterClass.Knight, 1, true, 100, 20, 100, 10, 25, 100);

        party.Add(test);
    }


}
