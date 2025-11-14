using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GuildMenuController : MonoBehaviour
{
    public GameObject Player;
    public static GuildMenuController instance;
    public GameObject PartyScroll;
    public GameObject StorageScroll;
    public GameObject characterHolder;
    public int selectedIndex = -1;
    public bool selectedInParty;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Hide();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        Player.gameObject.GetComponent<PlayerController>().enabled = true;
    }

    public void Show()
    {
        gameObject.SetActive(true);
        PartyScroll.GetComponent<PartyViewport>().FillCharactersParty();
        StorageScroll.GetComponent<StorageViewport>().FillCharactersStorage();
    }

    public void GetIndex()
    {
        selectedIndex = characterHolder.GetComponent<CharacterHolderCode>().Position;
    }

    public void GetParty()
    {
        selectedInParty = characterHolder.GetComponent<CharacterHolderCode>().Party;
    }

    public void ArrowUp()
    {
        if (selectedIndex == -1 || !selectedInParty) return;
        if (selectedIndex <= 0) return;

        var temp = CharacterData.party[selectedIndex];
        var tempAbove = CharacterData.party[selectedIndex - 1];

        CharacterData.party[selectedIndex - 1] = temp;
        CharacterData.party[selectedIndex] = tempAbove;

        UpdateIndexParty();

        PartyScroll.GetComponent<PartyViewport>().FillCharactersParty();

        selectedIndex = -1;
    }

    public void ArrowDown()
    {
        if (selectedIndex == -1 || !selectedInParty) return;
        if (selectedIndex >= CharacterData.party.Count - 1) return;

        var temp = CharacterData.party[selectedIndex];
        var tempBelow = CharacterData.party[selectedIndex + 1];

        CharacterData.party[selectedIndex + 1] = temp;
        CharacterData.party[selectedIndex] = tempBelow;

        UpdateIndexParty();

        PartyScroll.GetComponent<PartyViewport>().FillCharactersParty();

        selectedIndex = -1;
    }

    void UpdateIndexParty()
    {
        for (int i = 0;i < CharacterData.party.Count;i++)
        {
            Character temp = CharacterData.party[i];
            temp.position = i;
            CharacterData.party[i] = temp;
        }
    }
    void UpdateIndexStorage()
    {
        for (int i = 0; i < CharacterData.storage.Count; i++)
        {
            Character temp = CharacterData.storage[i];
            temp.position = i;
            CharacterData.storage[i] = temp;
        }
    }
    public void Switch()
    {
        if (selectedIndex == -1) return;

        if (selectedInParty)
        {
            var movingChar = CharacterData.party[selectedIndex];
            CharacterData.party.RemoveAt(selectedIndex);
            CharacterData.storage.Add(movingChar);
            UpdateIndexParty();
            UpdateIndexStorage();
        }
        else
        {
            if (CharacterData.party.Count < 4)
            {
                var movingChar = CharacterData.storage[selectedIndex];
                CharacterData.storage.RemoveAt(selectedIndex);
                CharacterData.party.Add(movingChar);
                UpdateIndexParty();
                UpdateIndexStorage();
            }
            else
            {
                return;
            }
        }
        PartyScroll.GetComponent<PartyViewport>().FillCharactersParty();
        StorageScroll.GetComponent<StorageViewport>().FillCharactersStorage();
        selectedIndex = -1;
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            this.Hide();
        }
    }
}
