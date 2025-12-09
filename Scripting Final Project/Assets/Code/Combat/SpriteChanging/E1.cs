using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E1 : MonoBehaviour
{
    public Animator animator;
    public void AttackAnim()
    {
        animator.SetTrigger("Attack");
    }
}
