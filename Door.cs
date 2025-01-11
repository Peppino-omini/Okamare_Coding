using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Door : MonoBehaviour
{

    
    [SerializeField][TextArea] string interactionText = "";
    string keyText = "I need the";
    [Tooltip("Is a key needed to open this door?")]
    [SerializeField] bool isKeyNeeded = true;   
    [Tooltip("Set it to true only if you need to open this door without key")]
    [ConditionalHide("isKeyNeeded")]
    public bool canOpen = false;
    [HideInInspector] public string key = null;


#if UNITY_EDITOR
    [CustomEditor(typeof(Door))]
    public class DoorEditor : Editor
    {

        public override void OnInspectorGUI()
        {
            //Call normal GUI(displaying "a" and any other variables you might have)
            base.OnInspectorGUI();

            // Reference the variables in the script
            Door doorEditor = (Door)target;

            if (doorEditor.isKeyNeeded)
            {
                doorEditor.canOpen = false;

                EditorGUILayout.Space();

                // Ensure the label and the value are on the same line
                EditorGUILayout.BeginHorizontal();

                // A label that says "b" (change b to B if you want it uppercase like default) and restrict its length.
                // You can change 50 to any other value
                EditorGUILayout.LabelField("KEY NEEDED:", GUILayout.MaxWidth(80));
                // Show and save the value of b
                doorEditor.key = EditorGUILayout.TextField(doorEditor.key);
                // If you would like to restrict the length of the int field, replace the above line with this one:
                // script.b = EditorGUILayout.IntField(script.b, GUILayout.MaxWidth(50)); // (or any other value other than 50)

                // doorEditor.canOpen = EditorGUILayout.BeginFadeGroup(0.2f);

                EditorGUI.indentLevel++;

                EditorGUILayout.EndHorizontal();

            }
        }
    }
#endif
    public void OnDoorInteract()
    {
        Debug.Log(key);

           
        if (canOpen)
        {
            Debug.Log("Changing scene");

        }
        else
        {
            StartCoroutine(OnExamineDoor());
            GameManager.gameManager.interactionText.transform.GetChild(0).gameObject.SetActive(false);
            GameManager.gameManager.interactionText.transform.GetChild(1).gameObject.SetActive(false);

        }

    }


    IEnumerator OnExamineDoor()
    {
        Time.timeScale = 0.0f;
        GameManager.gameManager.uiInteraction.SetActive(true);
        GameManager.gameManager.interactionText.text = (isKeyNeeded) ? keyText + " " + $"<color=green>{key}</color>" : interactionText;
        yield return new WaitUntil(() => Input.GetMouseButtonDown(0));
        Time.timeScale = 1f;
        GameManager.gameManager.uiInteraction.SetActive(false);
        GameManager.gameManager.interactionText.transform.GetChild(0).gameObject.SetActive(true);
        GameManager.gameManager.interactionText.transform.GetChild(1).gameObject.SetActive(true);
        GameManager.gameManager.isExamining = false;
    }
}
 


