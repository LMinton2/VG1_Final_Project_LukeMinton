using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StorageViewport : MonoBehaviour
{
    public Sprite wSprite;
    public Sprite kSprite;
    public Sprite rSprite;
    public Sprite mSprite;
    public Sprite tSprite;
    public Sprite cSprite;

    public RectTransform storageScroll;
    public GameObject characterHolder;

    public void SortStorage()
    {
        CharacterData.storage = CharacterData.storage.OrderBy(character => character.level).ToList();

        for (int i = 0; i < CharacterData.storage.Count; i++)
        {
            Character temp = CharacterData.storage[i];
            temp.position = i;
            CharacterData.storage[i] = temp;
        }
    }
    public void FillCharactersStorage()
    {
        SortStorage();

        foreach (Transform child in storageScroll)
            Destroy(child.gameObject);

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(storageScroll);


        Debug.Log("store");
        for (int i = 0; i < CharacterData.storage.Count; i++)
        {
            
            Debug.Log(CharacterData.storage[i].name);
            GameObject newCharacterHolder = Instantiate(characterHolder, storageScroll);
            var holderCode = newCharacterHolder.GetComponent<CharacterHolderCode>();
            holderCode.Position = CharacterData.storage[i].position;
            holderCode.Party = false;

            newCharacterHolder.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = CharacterData.storage[i].name;

            switch (CharacterData.storage[i].characterclass)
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

            newCharacterHolder.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = CharacterData.storage[i].characterclass.ToString()
                + "\n Level: " + CharacterData.storage[i].level.ToString()
                + "\n Health: " + CharacterData.storage[i].health.ToString()
                + "\n Attack: " + CharacterData.storage[i].attack.ToString()
                + "\n Accuracy: " + CharacterData.storage[i].accuracy.ToString()
                + "\n Crit: " + CharacterData.storage[i].crit.ToString()
                + "\n Dodge: " + CharacterData.storage[i].dodge.ToString()
                + "\n Speed: " + CharacterData.storage[i].speed.ToString();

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
