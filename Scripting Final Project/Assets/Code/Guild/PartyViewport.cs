using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using Unity.VisualScripting;

public class PartyViewport : MonoBehaviour
{
    public RectTransform partyScroll;
    public GameObject characterHolder;

    public void SortParty()
    {
        CharacterData.party = CharacterData.party.OrderBy(character => character.position).ToList();
    }
    public void FillCharactersParty()
    {
        SortParty();

        foreach (Transform child in partyScroll)
            Destroy(child.gameObject);

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(partyScroll);


        Debug.Log("party");
        for (int i = 0; i<CharacterData.party.Count; i++)
        {
            
            Debug.Log(CharacterData.party[i].name);
            GameObject newCharacterHolder = Instantiate(characterHolder, partyScroll);
            var holderCode = newCharacterHolder.GetComponent<CharacterHolderCode>();
            holderCode.Position = CharacterData.party[i].position;
            holderCode.Party = true;

            newCharacterHolder.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = CharacterData.party[i].name;
            newCharacterHolder.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = CharacterData.party[i].characterclass.ToString()
                + "\n Level: " + CharacterData.party[i].level.ToString()
                + "\n Health: " + CharacterData.party[i].health.ToString()
                + "\n Attack: " + CharacterData.party[i].attack.ToString()
                + "\n Accuracy: " + CharacterData.party[i].accuracy.ToString()
                + "\n Crit: " + CharacterData.party[i].crit.ToString()
                + "\n Dodge: " + CharacterData.party[i].dodge.ToString()
                + "\n Speed: " + CharacterData.party[i].speed.ToString();

            Button click = newCharacterHolder.GetComponent<Button>();
            click.onClick.AddListener(() =>
            {
                GuildMenuController.instance.characterHolder = newCharacterHolder;
                GuildMenuController.instance.GetIndex();
                GuildMenuController.instance.GetParty();
            });

        }
    }
}
