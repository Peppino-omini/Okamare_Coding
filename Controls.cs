using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Controls : MonoBehaviour 
{
    [HideInInspector] public float MOVEMENT;
    [HideInInspector] public float ROTATION;
    [HideInInspector] public bool RUN;
    [HideInInspector] public bool QUICKTURN;
    [HideInInspector] public bool PAUSE;
    [HideInInspector] public bool INVENTORY;
    [HideInInspector] public bool INTERACTION;
    [HideInInspector] public bool AIM;
    [HideInInspector] public bool SHOOT;

    public void Update()
    {
        MOVEMENT = Input.GetAxisRaw("Vertical");
        ROTATION = Input.GetAxisRaw("Horizontal");


        RUN = Input.GetKey(KeyCode.LeftShift) && Input.GetKey(KeyCode.W) || Input.GetButton("Action") && MOVEMENT > 0;
        QUICKTURN = Input.GetKeyDown(KeyCode.Q) || Input.GetButtonDown("Action") && MOVEMENT < 0;

        PAUSE = Input.GetKeyDown(KeyCode.Escape) || Input.GetButtonDown("Pause");
        INVENTORY = Input.GetKeyDown(KeyCode.Tab) || Input.GetButtonDown("Inventory");
        INTERACTION = Input.GetKeyDown(KeyCode.E);

        AIM = Input.GetMouseButton(1);
        SHOOT = Input.GetMouseButtonDown(0);
    }
    

}
