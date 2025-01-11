using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PropInteraction : MonoBehaviour
{
    [SerializeField] [TextArea] string examineText = null;


    public void OnExamineProp()
    {
        StartCoroutine(ExamineProp());
        GameManager.gameManager.interactionText.transform.GetChild(0).gameObject.SetActive(false);
        GameManager.gameManager.interactionText.transform.GetChild(1).gameObject.SetActive(false);
    }

     IEnumerator ExamineProp()
     {
        Time.timeScale = 0.0f;
        GameManager.gameManager.uiInteraction.SetActive(true);
        GameManager.gameManager.interactionText.text = examineText;
        yield return new WaitUntil(() => Input.GetMouseButtonDown(0));
        Time.timeScale = 1f;
        GameManager.gameManager.uiInteraction.SetActive(false);
        GameManager.gameManager.interactionText.transform.GetChild(0).gameObject.SetActive(true);
        GameManager.gameManager.interactionText.transform.GetChild(1).gameObject.SetActive(true);
        GameManager.gameManager.isExamining = false;
     }
}
