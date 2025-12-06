using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class C3 : MonoBehaviour
{
    public Sprite wSprite;
    public Sprite kSprite;
    public Sprite rSprite;
    public Sprite mSprite;
    public Sprite tSprite;
    public Sprite cSprite;

    public Button button;
    public Animator animator;

    void OnEnable()
    {
        switch (CharacterData.party[2].characterclass)
        {
            case CharacterClass.Warrior:
                button.image.sprite = wSprite;
                button.image.SetNativeSize();
                button.image.raycastPadding = new Vector4(100, 0, 200, 50);
                button.GetComponent<RectTransform>().anchoredPosition = new Vector2(-340, 240);
                animator.SetInteger("Class", 0);
                break;
            case CharacterClass.Knight:
                button.image.sprite = kSprite;
                button.image.SetNativeSize();
                button.image.raycastPadding = new Vector4(0, 0, 150, 0);
                button.GetComponent<RectTransform>().anchoredPosition = new Vector2(-310, 240);
                animator.SetInteger("Class", 1);
                break;
            case CharacterClass.Ranger:
                button.image.sprite = rSprite;
                button.image.SetNativeSize();
                button.image.raycastPadding = new Vector4(600, 0, 620, 400);
                button.GetComponent<RectTransform>().anchoredPosition = new Vector2(-385, 240);
                animator.SetInteger("Class", 2);
                break;
            case CharacterClass.Mage:
                button.image.sprite = mSprite;
                button.image.SetNativeSize();
                button.image.raycastPadding = new Vector4(0, 0, 200, 70);
                button.GetComponent<RectTransform>().anchoredPosition = new Vector2(-260, 240);
                animator.SetInteger("Class", 3);
                break;
            case CharacterClass.Thief:
                button.image.sprite = tSprite;
                button.image.SetNativeSize();
                button.image.raycastPadding = new Vector4(600, 0, 620, 400);
                button.GetComponent<RectTransform>().anchoredPosition = new Vector2(-385, 240);
                animator.SetInteger("Class", 4);
                break;
            case CharacterClass.Cleric:
                button.image.sprite = cSprite;
                button.image.SetNativeSize();
                button.image.raycastPadding = new Vector4(0, 0, 150, 70);
                button.GetComponent<RectTransform>().anchoredPosition = new Vector2(-310, 240);
                animator.SetInteger("Class", 5);
                break;
        }
        Debug.Log("Class parameter at runtime: " + animator.GetInteger("Class"));
    }

    private void Start()
    {
        button.image.SetNativeSize();
    }


    public void AttackAnim()
    {
        animator.SetTrigger("Attack");
        button.image.SetNativeSize();
    }
}