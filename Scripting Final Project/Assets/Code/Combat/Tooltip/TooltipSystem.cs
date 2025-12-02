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
        instance.tooltipController.gameObject.SetActive(true);
        header.text = CharacterData.SkillsByClass[CharacterData.activeCharacter.id][skillID].name;
        content.text = CharacterData.SkillDescriptions[CharacterData.SkillsByClass[CharacterData.activeCharacter.id][skillID].name];
    }

    public void Hide()
    {
        instance.tooltipController.gameObject.SetActive(false);
    }
}
