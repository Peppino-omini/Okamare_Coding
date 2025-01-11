using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PlayerManager : MonoBehaviour
{
    [Header("SPEED VALUES")]
    [SerializeField] float moveSpeed = 2f;
    [SerializeField] float runningSpeed = 4f;
    float startMoveSpeed;
    [SerializeField] float rotSpeed = 2f;

    [Space(5)]

    [Header("ANIMATOR BOOLS")]
    public bool isMoving = false;
    public bool isMovingBack = false;
    public bool isQuickTurning = false;
    public bool isRunning = false;
    [HideInInspector]public Animator animator;
    public bool anyWeaponEquipped = false;
    Rigidbody rb;
    Controls controls;

    [Header("Weapons")]
    public List<GameObject> weapons = new List<GameObject>();
    public GameObject M1911;
    public GameObject M1911S;
    SimpleShoot M1911Shoot;

    // Start is called before the first frame update
    void Start()
    {
        controls = GetComponent<Controls>();

        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        animator = GetComponent<Animator>();
        startMoveSpeed = moveSpeed;
        M1911Shoot = M1911.transform.GetChild(0).GetComponent<SimpleShoot>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //Quaternion playerRotation = new Quaternion(0f, transform.rotation.y, 0f, transform.rotation.w);

        float moveForward = controls.MOVEMENT;
        float rotate = controls.ROTATION;

        isMoving = moveForward > 0 && !isQuickTurning;
        isMovingBack = moveForward < 0;
        isRunning = controls.RUN;
        isQuickTurning = animator.GetBool("IsQuickTurning");
        
        AnimateMove();


        Vector3 movement = new Vector3(0f, 0f, moveForward * moveSpeed * Time.deltaTime);
        Vector3 rotation = new Vector3(0f, rotate * Time.deltaTime, 0f);

        if (controls.QUICKTURN && isMovingBack && !isQuickTurning && !controls.AIM)
        {
            animator.CrossFade("QuickTurn", 0.25f);
            animator.SetBool("IsQuickTurning", true);
        }

        if (isQuickTurning)
            isMovingBack = true;
        
       
        //else if (controls.QUICKTURN && !isMoving)
        //{
        //    animator.Play("QuickTurn");
        //    animator.SetBool("IsQuickTurning", true);
        //    //Vector3 animRotation = animator.rootRotation.eulerAngles;
        //    //transform.rotation = Quaternion.Euler(new Vector3 (animRotation.x, animRotation.y + 180f, animRotation.z));
        //}
        Vector3 direction = rb.rotation * movement;

        if (!isQuickTurning)
        {
            if(!controls.AIM || !anyWeaponEquipped)
                rb.MovePosition(rb.position + direction);
            transform.Rotate(rotation, rotSpeed);
        }
      

        if (controls.RUN)
            moveSpeed = runningSpeed;
        else
            moveSpeed = startMoveSpeed;

        if (controls.AIM && anyWeaponEquipped)
        {

            float currentWeight = animator.GetLayerWeight(1);

            currentWeight = Mathf.MoveTowards(currentWeight, 1, 1.5f * Time.deltaTime);

            animator.SetLayerWeight(1, currentWeight);

            if (controls.SHOOT)
            {
                AudioSource weaponSource;

                switch (GameManager.gameManager.weaponEquipped.Name)
                {

                    case "M1911":
                        weaponSource = M1911.GetComponent<AudioSource>();

                        if (GameManager.gameManager.weaponEquipped.Ammo > 0)
                        {
                            M1911Shoot.gunAnimator.SetTrigger("Fire");
                            weaponSource.clip = GameManager.gameManager.weaponEquipped.weaponSounds[0];
                            weaponSource.Play();
                            GameManager.gameManager.weaponEquipped.Ammo--;
                            GameManager.gameManager.weaponEquipped.ammoUI.text = GameManager.gameManager.weaponEquipped.Ammo.ToString();
                        }
                        else
                        {
                            weaponSource.clip = GameManager.gameManager.weaponEquipped.weaponSounds[1];
                            weaponSource.Play();
                            Debug.Log("arma scarica");
                        }
                        break;
                }
            }
        }
        else if(animator.GetLayerWeight(1) <= 1 && animator.GetLayerWeight(1) > 0)
        {
            float currentWeight = animator.GetLayerWeight(1);

            currentWeight = Mathf.MoveTowards(currentWeight, 0, 1.5f * Time.deltaTime);

            animator.SetLayerWeight(1, currentWeight);
        }

      
    }


    void AnimateMove()
    {
        if (isMoving)
        {
            animator.SetBool("IsMoving", true);
        }
        else
        {
            animator.SetBool("IsMoving", false);
        }

        if (controls.RUN)
        {
            animator.SetBool("IsRunning", true);
        }
        //else if (isMoving)
        //{
        //    animator.SetBool("IsRunning", false);
        //    animator.SetBool("IsMoving", true);
        //}
        else
        {
            animator.SetBool("IsRunning", false);
        }

        if (isMovingBack)
        {
            animator.SetBool("IsMovingBack", true);
        }
        else
        {
            animator.SetBool("IsMovingBack", false);
        }

        

    }

    public void QuickTurn()
    {
        Vector3 animRotation = animator.rootRotation.eulerAngles;
        transform.rotation = Quaternion.Euler(new Vector3 (animRotation.x, animRotation.y + 180f, animRotation.z));
        animator.SetBool("IsQuickTurning", false);
    }

}
