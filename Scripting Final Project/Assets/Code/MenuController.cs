using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MenuController : MonoBehaviour
{
    public static MenuController instance;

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

    void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            this.Hide();
        }
    }
}
