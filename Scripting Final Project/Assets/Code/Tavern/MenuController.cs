using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    public GameObject Player;
    public static MenuController instance;
    public Button CharacterMake;
    public TMP_Dropdown ClassSelector;
    public TMP_Text ClassDisplay;
    public TMP_InputField InputName;
    public int ClassIndex;
    public TMP_Text ClassDescription;
    public TMP_Text CharAvail;

    void Awake()
    {
        instance = this;
        Hide();
    }

    public GameObject RecruitMenu;
    public GameObject CharacterCreator;
    void SwitchMenu(GameObject someMenu)
    {
        RecruitMenu.SetActive(false); //add more menus as needed for universal functionality
        CharacterCreator.SetActive(false);

        someMenu.SetActive(true); //sets specific menu to true
    }

    public void ShowRecruitMenu()
    {
        SwitchMenu(RecruitMenu);
    }

    public void ShowCharacterCreatorMenu()
    {
        if (CharacterData.charactersAvailable > 0)
        {
            SwitchMenu(CharacterCreator);
        }
    }

    public void Show()
    {
        ShowRecruitMenu();
        gameObject.SetActive(true);
        if (CharacterData.charactersAvailable <= 0)
        {
            CharacterMake.interactable = false;
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        Player.gameObject.GetComponent<PlayerController>().enabled = true;
    }

    public void DropdownChange() //create another function in the menu that calls this, pulls the selected value
    {
        ClassIndex = ClassSelector.value;
        if (ClassIndex == 0)
        {
            ClassDescription.text = "Warriors are a balanced class, boasting moderate strength and resiliance. They approach every fight head on, overwhelming their opponents with their strength.";
        } else if (ClassIndex == 1)
        {
            ClassDescription.text = "Knights are known for their courage in the face of opposition. They focus on protecting their teammates, making up for their lack of damage with impenitrable defenses";
        } else if (ClassIndex == 2)
        {
            ClassDescription.text = "Rangers are quick and efficient fighters, focusing on strategically elminating their foes from a distance. No target is ever safe from a proficient ranger.";
        } else if (ClassIndex == 3)
        {
            ClassDescription.text = "Mages are expert wielders of the arcane, anihilating their foes with wide-ranging spells and debilitating debuffs. While they often have frail constitutions, their utility makes them indespensible";
        } else if (ClassIndex == 4)
        {
            ClassDescription.text = "Thiefs are the masters of stealth, able to quickly execute their targets with unparalleled speed. While often outclassed in direct conflict, they excel at disrupting backline opponents.";
        } else if (ClassIndex == 5)
        {
            ClassDescription.text = "Clerics are members of the holy order, focusing on sustaining and aiding their teammates with light magic and holy rituals. The buffs they give are essential to any party.";
        }
    }
    
    
    public void CreateCharacterSelectedClass()
    {//use indexing of the CharacterClass to get the stats and get character input to get name
        if (CharacterData.charactersAvailable > 0) {
            name = InputName.text;
            //add a while statement to disable creation while name is null
            Character Hero = new Character(CharacterData.currentID, CharacterData.party.Count, 1, name, (CharacterClass)ClassIndex, 1, true,
                CharacterData.healthMult[ClassIndex], CharacterData.attackMult[ClassIndex], CharacterData.accuracyMult[ClassIndex],
                CharacterData.dodgeMult[ClassIndex], CharacterData.critMult[ClassIndex], CharacterData.speedByClass[ClassIndex], 0, new List<ActiveBuff>(), new List<ActiveBuff>());

            List<Skill> clonedSkills = new List<Skill>();
            foreach (Skill s in CharacterData.ListofSkillLists[ClassIndex])
            {
                clonedSkills.Add(s);
            }

            CharacterData.SkillsByClass.Add(CharacterData.currentID, clonedSkills);
            CharacterData.currentID++;

            if (CharacterData.party.Count < 4)
            {
                Hero.position = CharacterData.party.Count;
                CharacterData.party.Add(Hero);
            }
            else
            {
                CharacterData.storage.Add(Hero);
            }

            for (int i = 0; i < CharacterData.party.Count; i++)
            {
                Debug.Log(CharacterData.party[i].name
                + "\n " + CharacterData.party[i].characterclass.ToString()
                + "\n Level: " + CharacterData.party[i].level.ToString()
                + "\n Health: " + CharacterData.party[i].health.ToString()
                + "\n Attack: " + CharacterData.party[i].attack.ToString()
                + "\n Accuracy: " + CharacterData.party[i].accuracy.ToString()
                + "\n Crit: " + CharacterData.party[i].crit.ToString()
                + "\n Dodge: " + CharacterData.party[i].dodge.ToString()
                + "\n Speed: " + CharacterData.party[i].speed.ToString());
            }
            CharacterData.charactersAvailable -= 1;
        }
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            this.Hide();
        }

        CharAvail.text = "Heroes Available: " + CharacterData.charactersAvailable.ToString();
        ClassDisplay.GetComponent<TextMeshProUGUI>().text = "Class: " + (CharacterClass)ClassIndex;
    }
}
