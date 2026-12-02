using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Rewired;

public class MageWard : MonoBehaviour, Special {

    public float cost = 5;
    public GameObject mWObj;
    public float baseDamage = 5;
    public float fullDamage;
    public float cDown = 6;
    public bool cDActive = false;
    public float specialSlot;
    Vector3 parentPosition;
    public GameObject instaPoint;
    public PlayerStats stats;
    public Vector3 instOffset;
    CharacterController playerControl;
    GameObject newProjectile;
    public Animator anim;
    PlayerAttack pAttack;
    public bool isEnabled;
    public LayerMask layer;

    public bool holdingShield;

    public PlayerReferences playerRefs;
    public Player rePlayer;


    public void Activate()
    {
        if (isEnabled)
        {
            newProjectile = Instantiate(mWObj, parentPosition, instaPoint.transform.rotation, gameObject.transform);
            newProjectile.GetComponent<MWEffect>().effectStrength = fullDamage;
            anim.SetBool("Special 2", false);
        }

    }

    public void DrainMana()
    {
        stats.ChangeMana(cost);
    }

    public void DeleteShield()
    {
        anim.SetBool("SpecTwoEnd", true);
        Destroy(newProjectile);
        cDActive = true;
        StartCoroutine(Ongoing(cDown));

    }

    public void ReturnAnim()
    {
        anim.SetBool("SpecTwoEnd", false);
    }

    public void Cancel()
    {
        throw new System.NotImplementedException();
    }

    public IEnumerator Ongoing(float cooldown)
    {
        yield return new WaitForSeconds(cDown);
        cDActive = false;
        Debug.Log("Cooldown is" + " " + cDActive);
        StopCoroutine(Ongoing(cDown));
    }

    // Use this for initialization
    void Start () {
        playerRefs = GetComponent<PlayerReferences>();
        playerControl = playerRefs.controller;
        anim = playerRefs.anim;
        pAttack = playerRefs.attack;
        rePlayer = playerRefs.rePlayer;
        
        Debug.Log("isEnabled? " + isEnabled);

    }
	
	// Update is called once per frame
	void Update () {

        parentPosition = instaPoint.transform.position;
        stats = playerRefs.stats;
        fullDamage = baseDamage + (stats.CurrentIntelligence / 2);
        

        if (rePlayer.GetButtonDown("Special") && stats.CurrentMana >= cost && cDActive == false)
        {
            anim.SetBool("Special 2", true);
            //Activate();
        }

        else
        {

        }

        if (newProjectile != null & rePlayer.GetButton("Special") & !holdingShield)
        {
            stats.concentrating = true;
            holdingShield = true;
            InvokeRepeating("DrainMana", 1, 1);
        }

        else if (newProjectile != null & !rePlayer.GetButton("Special") || stats.CurrentMana < cost)
        {
            
            stats.concentrating = false;
            holdingShield = false;
            DeleteShield();
            CancelInvoke("DrainMana"); 
             
        }
    }
}

