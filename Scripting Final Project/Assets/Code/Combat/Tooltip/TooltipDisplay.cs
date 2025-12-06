using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TooltipDisplay : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public int skillID;
    public TooltipSystem tooltipSystem;
    IEnumerator ShowTimer()
    {
        yield return new WaitForSeconds(1.0f);
        try 
        {     
            tooltipSystem.Show(skillID);
        } 
        catch (System.Exception e)
        {
            Debug.LogException(e);
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        StartCoroutine("ShowTimer");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        StopCoroutine("ShowTimer");
        tooltipSystem.Hide();
    }
}
