using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TooltipSystem : MonoBehaviour
{
    private static TooltipSystem instance;
    public static CombatMenu combatMenu;

    public TooltipController tooltipController;
    public TextMeshProUGUI header;
    public TextMeshProUGUI content;

    public void Awake()
    {
        instance = this;
    }

    public void Start()
    {
        Hide();
    }

    public void Show(int skillID)
    {
        if (skillID < 0)
        {
            Hide();
            return;
        }

        try
        {
            instance.tooltipController.gameObject.SetActive(true);

            var charID = CharacterData.activeCharacter.id;

            if (!CharacterData.SkillsByClass.ContainsKey(charID) ||
                skillID >= CharacterData.SkillsByClass[charID].Count)
            {
                Hide();
                return;
            }

            var skill = CharacterData.SkillsByClass[charID][skillID];

            header.text = skill.name;

            if (CharacterData.SkillDescriptions.ContainsKey(skill.name))
                content.text = CharacterData.SkillDescriptions[skill.name];
            else
                content.text = "";
        }
        catch (System.Exception e)
        {
            Debug.LogException(e);
        }
    }


    public void Hide()
    {
        instance.tooltipController.gameObject.SetActive(false);
    }
}
