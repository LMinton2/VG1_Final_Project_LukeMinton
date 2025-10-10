using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    public static MenuController instance;
    public Button CharacterMake;
    public TMP_Dropdown ClassSelector;
    public int ClassIndex;

    void Awake()
    {
        instance = this;
        Hide();
    }

    public GameObject RecruitMenu;
    public GameObject PartyMenu;
    void SwitchMenu(GameObject someMenu)
    {
        RecruitMenu.SetActive(false); //add more menus as needed for universal functionality
        PartyMenu.SetActive(false);

        someMenu.SetActive(true); //sets specific menu to true
    }

    public void ShowRecruitMenu()
    {
        SwitchMenu(RecruitMenu);
    }

    public void ShowPartyMenu()
    {
        SwitchMenu(PartyMenu);
    }

    public void Show()
    {
        ShowRecruitMenu();
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void SetParty()
    {
        Character Raven = new Character(1, 1, 1, "Raven", CharacterClass.Warrior, 1, true, 100, 100, 100, 10, 10, 100, 0);
        CharacterData.party.Add(Raven);
    }

    public void DropdownChange() //create another function in the menu that calls this, pulls the selected value
    {
        ClassIndex = ClassSelector.value;
    }
    
    public void CreateCharacterSelectedClass()
    {//use indexing of the CharacterClass to get the stats and get character input to get name
        Character Raven = new Character(1, 1, 1, "Raven", (CharacterClass)ClassIndex, 1, true, 100, 100, 100, 10, 10, 100, 0);
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            this.Hide();
        }
    }
}
