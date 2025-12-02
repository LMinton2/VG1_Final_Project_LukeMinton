using System.Collections;
using System.Collections.Generic;
using UnityEditor.UI;
using UnityEngine;
using UnityEngine.UI;

public class C1 : MonoBehaviour
{
    public Sprite wSprite;
    public Sprite kSprite;
    public Sprite rSprite;
    public Sprite mSprite;
    public Sprite tSprite;
    public Sprite cSprite;

    public Button button;
    public Animator animator;

    void Awake()
    {
        switch (CharacterData.party[0].characterclass)
        {
            case CharacterClass.Warrior:
                button.image.sprite = wSprite;
                button.image.SetNativeSize();
                animator.SetInteger("Class", 0);
                break;
            case CharacterClass.Knight:
                button.image.sprite = kSprite;
                button.image.SetNativeSize();
                animator.SetInteger("Class", 1);
                break;
            case CharacterClass.Ranger:
                button.image.sprite = rSprite;
                button.image.SetNativeSize();
                animator.SetInteger("Class", 2);
                break;
            case CharacterClass.Mage:
                button.image.sprite = mSprite;
                button.image.SetNativeSize();
                animator.SetInteger("Class", 3);
                break;
            case CharacterClass.Thief:
                button.image.sprite = tSprite;
                button.image.SetNativeSize();
                animator.SetInteger("Class", 4);
                break;
            case CharacterClass.Cleric:
                button.image.sprite = cSprite;
                button.image.SetNativeSize();
                animator.SetInteger("Class", 5);
                break;
        }
        Debug.Log("Class parameter at runtime: " + animator.GetInteger("Class"));
    }
}

//set up children objects of the button, using this same script and everything. The buttons will be invisible behind the sprites, which can be animated