using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class PartyViewport : MonoBehaviour
{
    public Sprite wSprite;
    public Sprite kSprite;
    public Sprite rSprite;
    public Sprite mSprite;
    public Sprite tSprite;
    public Sprite cSprite;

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

            switch (CharacterData.party[i].characterclass)
            {
                case CharacterClass.Warrior:
                    newCharacterHolder.transform.GetChild(1).GetComponent<Image>().sprite = wSprite;
                    break;
                case CharacterClass.Knight:
                    newCharacterHolder.transform.GetChild(1).GetComponent<Image>().sprite = kSprite;
                    break;
                case CharacterClass.Ranger:
                    newCharacterHolder.transform.GetChild(1).GetComponent<Image>().sprite = rSprite;
                    break;
                case CharacterClass.Mage:
                    newCharacterHolder.transform.GetChild(1).GetComponent<Image>().sprite = mSprite;
                    break;
                case CharacterClass.Thief:
                    newCharacterHolder.transform.GetChild(1).GetComponent<Image>().sprite = tSprite;
                    break;
                case CharacterClass.Cleric:
                    newCharacterHolder.transform.GetChild(1).GetComponent<Image>().sprite = cSprite;
                    break;
            }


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
