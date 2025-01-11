using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{

    public static GameManager gameManager { get; private set; }

    [Header("UI")]
    GameObject uiManager;
    GameObject canvas;
    CanvasGroup canvasGroup;
    GameObject inventoryManager;
    GameObject inventoryCanvas;
    GameObject inventorySlots;
    public GameObject slotPrefab;
    GameObject[] slotsInstance = new GameObject[6];
    [HideInInspector] public GameObject uiInteraction;
    [HideInInspector] public TextMeshProUGUI interactionText;

    [SerializeField] private bool isPaused = false;
    public bool isFading;
    public bool IsPaused
    { 
        get { return IsPaused; }
        set { isPaused = value; }
    }
    public bool isInventoryOpen = false;

    PlayerManager player;
    CapsuleCollider playerCollider;
    Controls controls;


    [Header("Interaction")]
    GameObject weaponPickUp;
    public GameObject activeWeapon;
    public Weapon pickedUpWeapon;
    public Weapon weaponEquipped;

    int objectsInInv = 0;
    bool isInvFull = false;
    public bool isExamining = false;

    [Header("FootstepsAudio")]
    [SerializeField] private GameObject footstepAudio;
    AudioSource footstepsSource;
    [SerializeField] AudioClip[] metalFloorClips;
    [SerializeField] AudioClip[] runMetalFloorClips;
    [SerializeField] LayerMask ground;
    [SerializeField] float walkStepSpeed = 1.2f;
    [SerializeField] float runStepSpeed = 0.5f;
    float cooldownStep => player.isRunning ? runStepSpeed : walkStepSpeed;
    float footstepTimer = 0.5f;


    [Header("FPS")]
    float currentTime = 0.0f;
    public TextMeshProUGUI fpsText;


    public float radius;
    public float offset;
    public float maxDis;
    private void Awake()
    {
        // If there is an instance, and it's not me, delete myself.

        if (gameManager != null && gameManager != this)
        {
            Destroy(this);
        }
        else
        {
            gameManager = this;
        }

        Application.targetFrameRate = 60;

    }

    // Start is called before the first frame update
    void Start()
    {
        //InvokeRepeating(nameof(ShowFPS), 1f, 0.5f);
        StartCoroutine(InvokeForFPS(1f));

        controls = GetComponent<Controls>();

        uiManager = transform.GetChild(0).gameObject;
        canvas = uiManager.transform.GetChild(0).gameObject;
        canvasGroup = canvas.GetComponent<CanvasGroup>();
        player = GameObject.FindFirstObjectByType<PlayerManager>();
        playerCollider = player.GetComponent<CapsuleCollider>();

        inventoryManager = transform.GetChild(2).gameObject;
        inventoryCanvas = inventoryManager.transform.GetChild(0).gameObject;
        inventorySlots = inventoryCanvas.transform.GetChild(0).transform.GetChild(3).gameObject;
        //slotPrefab = inventorySlots.transform.GetChild(0).gameObject;
        GameObject slots;

        for (int i = 0; i < 6; i++)
        {
            slots = Instantiate(slotPrefab, inventorySlots.transform);
            slotsInstance[i] = slots;

        }

        uiInteraction = transform.GetChild(3).gameObject;
        interactionText = uiInteraction.transform.GetChild(0).transform.GetChild(0).GetComponent<TextMeshProUGUI>();

        footstepsSource = footstepAudio.GetComponent<AudioSource>();

        canvasGroup.interactable = false;
    }

    // Update is called once per frame
    void Update()
    {

        //RaycastHit hit;

        //Vector3 ray = player.transform.position + playerCollider.center;

        Collider[] hitColliders = Physics.OverlapSphere(player.transform.position + playerCollider.center + player.transform.forward * 0.4f,1f);

        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Door") && !isExamining)
            {
                if (controls.INTERACTION)
                {
                    Door doorInteract = hitCollider.GetComponent<Door>();
                    doorInteract.OnDoorInteract();
                    isExamining = true;
                }
               
            }

            if (hitCollider.CompareTag("Prop") && !isExamining)
            {
                if (controls.INTERACTION)
                {
                    PropInteraction propInteract = hitCollider.GetComponent<PropInteraction>();
                    propInteract.OnExamineProp();
                    isExamining = true;
                }

            }

            if (hitCollider.CompareTag("Weapon") && !isExamining)
            {
                if (controls.INTERACTION)
                {
                    uiInteraction.SetActive(true);
                    weaponPickUp = hitCollider.gameObject;
                    pickedUpWeapon = weaponPickUp.GetComponent<Weapon>();
                    interactionText.text = $"Will you pick up the <color=green>{pickedUpWeapon.Name}</color>?";
                    Time.timeScale = 0;
                    isExamining = true;

                }
            }
        }
            //Debug.DrawRay(ray, player.transform.forward * 2, Color.red, 2f);

           
        


        if (controls.PAUSE && !isFading && !isInventoryOpen)
        {
            Pause();
        }   

        if(controls.INVENTORY && !isPaused)
        {
            OpenInventory();
        }

       //footstepTimer -= Time.deltaTime;

        PlayFootstepsAudio();
    }

    private void PlayFootstepsAudio()
    {
        if (!player.isMoving && !player.isMovingBack) return;

        footstepTimer -= Time.deltaTime;
      
        if(footstepTimer <= 0)
        {
            if (Physics.Raycast(footstepAudio.transform.position, Vector3.down, out RaycastHit hit, 3f, ground))
            {
                Debug.DrawRay(footstepAudio.transform.position, Vector3.down, Color.red, 0.5f);

                switch (hit.collider.tag)
                {
                    case "FOOTSTEPS/MetFloor":
                        footstepsSource.clip = player.isRunning ? runMetalFloorClips[Random.Range(0, runMetalFloorClips.Length)] : metalFloorClips[Random.Range(0,metalFloorClips.Length)];
                        footstepsSource.Play();
                        break;
                }
            }

            footstepTimer = cooldownStep;

        }

    }

    public void OpenInventory()
    {
        isInventoryOpen = !isInventoryOpen;
        inventoryManager.SetActive(isInventoryOpen);
        Time.timeScale = (isInventoryOpen) ? 0 : 1f;

        //for (int i = 0; i < slotsInstance.Length; i++)
        //{
        //    Destroy(slotsInstance[i]);
        //}
    }

    public void Pause()
    {
        StartCoroutine(FadeUI());
        isFading = true;
        isPaused = !isPaused;
        Time.timeScale = (isPaused) ? 0f : 1f;
        if (!isPaused)
        {
            canvasGroup.interactable = false;
        }
    }
    IEnumerator FadeUI()
    {

        float elapsedTime = 0.0f;
        float duration = 1.5f;
        float startAlpha = canvasGroup.alpha;
        float endAlpha = (canvasGroup.alpha == 1) ? 0 : 1; 

        if(startAlpha == 0)
            uiManager.SetActive(true);

        while(elapsedTime < duration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration);
            yield return null;
        }

        if (startAlpha == 1)
            uiManager.SetActive(false);

        isFading = false;

        if (isPaused)
            canvasGroup.interactable = true;
        else
        {
            canvas.transform.GetChild(0).GetChild(0).gameObject.SetActive(true);
            canvas.transform.GetChild(0).GetChild(1).gameObject.SetActive(false);
        }

    }

    public void PickUpWeapon()
    {
        if (isInvFull)
        {
            interactionText.text = "Inventory is full!";
            return;
        }

        Weapon slotWeapon;

        uiInteraction.SetActive(false);
        Time.timeScale = 1f;

        for (int i = 0; i < slotsInstance.Length; i++)
        {
            if (slotsInstance[i].GetComponent<Button>().image.sprite == null)
            {
                slotsInstance[i].GetComponent<Button>().image.sprite = pickedUpWeapon.weaponImage;
                slotsInstance[i].transform.GetChild(0).gameObject.SetActive(true);
                slotsInstance[i].transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = pickedUpWeapon.Ammo.ToString();
                pickedUpWeapon.ammoUI = slotsInstance[i].transform.GetChild(0).GetComponent<TextMeshProUGUI>();
                slotsInstance[i].AddComponent(pickedUpWeapon.GetType());
                slotWeapon = slotsInstance[i].GetComponent<Weapon>();
                SetWeaponInfo(slotWeapon);
                slotsInstance[i].GetComponent<Button>().onClick.AddListener(() => EquipObject(i));
                objectsInInv++;
                if (objectsInInv >= slotsInstance.Length)
                    isInvFull = true;
                Destroy(weaponPickUp);
                isExamining = false;
                return;
            }
        }

    }

    public void CancelInteraction()
    {
        uiInteraction.SetActive(false);
        isExamining = false;
        Time.timeScale = 1f;
    }

    void SetWeaponInfo(Weapon weapon)
    {
        weapon.Name = pickedUpWeapon.Name;
        weapon.MaxAmmo = pickedUpWeapon.MaxAmmo;
        weapon.Ammo = pickedUpWeapon.Ammo;
        weapon.Damage = pickedUpWeapon.Damage;
        weapon.weaponImage = pickedUpWeapon.weaponImage;
        weapon.ammoUI = pickedUpWeapon.ammoUI;

        for (int i = 0; i < weapon.weaponSounds.Length; i++)
        {
            weapon.weaponSounds[i] = pickedUpWeapon.weaponSounds[i];
        }
    }

    public void EquipObject(int slot)
    {
        if (activeWeapon != null)
            activeWeapon.SetActive(false);

        weaponEquipped = slotsInstance[slot].GetComponent<Weapon>();

        switch (weaponEquipped.Name)
        {
            case "M1911":
                weaponEquipped.IsEquipped = !weaponEquipped.IsEquipped;
                player.M1911.SetActive(weaponEquipped.IsEquipped);
                activeWeapon = player.M1911.activeInHierarchy ? player.M1911 : null;
                break;
        }
        player.anyWeaponEquipped = weaponEquipped.IsEquipped;


    }

    IEnumerator InvokeForFPS(float duration)
    {
        while (true)
        {
            float timeElapsed = 0;

            while (timeElapsed < duration)
            {
                timeElapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            SendMessage("ShowFPS");
        }
        
    }
    public void ShowFPS()
    {
        currentTime += (Time.unscaledDeltaTime - currentTime) * 0.1f;
        float fpsCount = 1.0f / currentTime;
        fpsText.text = "FPS: " + Mathf.Ceil(fpsCount).ToString();
    }

    //private void OnDrawGizmos()
    //{
    //    Gizmos.color = Color.red;
    //    Gizmos.DrawSphere(player.transform.position + playerCollider.center + player.transform.up * offset, radius);
    //}
}
