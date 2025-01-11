using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using TMPro;
using UnityEngine;

public class Weapon : MonoBehaviour
{

    [SerializeField] int maxAmmo;
    [SerializeField] int ammo;
    [SerializeField] float damage;
    public Sprite weaponImage;
    [SerializeField] string _name;
    public TextMeshProUGUI ammoUI;
    bool isEquipped = false;

    public AudioClip[] weaponSounds = new AudioClip[2];
    public int MaxAmmo
    {
        get { return maxAmmo; }
        set { maxAmmo = value; }
    }
    public int Ammo
    {
        get { return ammo; }
        set { ammo = value; }
    }

    public float Damage
    {
        get { return damage; }
        set { damage = value; }
    }

    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    public bool IsEquipped
    {
        get { return isEquipped; }
        set { isEquipped = value; }
    }

   
}