using Rewired;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VitalShot : MonoBehaviour, Special {

    [SerializeField] PlayerReferences playerRefs;
    public float cost = 30;
    public GameObject arrowObj;
    public float baseDamage = 0;
    public float fullDamage;
    public float vulnDura; 
    public float cDown = 3;
    public bool cDActive = false;
    [SerializeField] bool canFire;
    Vector3 parentPosition;
    public GameObject instaPoint;
    public PlayerStats stats;
    public Vector3 instOffset;
    CharacterController playerControl;
    GameObject newProjectile;
    public Animator anim;
    PlayerAttack pAttack;
    Player rePlayer;

    public Canvas vitalCanvas;
    public Text nameText; 
    public Text attTex;
    public Text intTex;
    public Text armTex;
    public Text wtTex;
    public Toggle stunTog;
    public Toggle burnTog;
    public Toggle poisonTog;
    public Toggle buffTog;
    public Toggle vulnTog; 
    public string eName;
    public string eATT;
    public string eInt;
    public string eArm;
    public string eWT;
    public bool stunStat;
    public bool burnStat;
    public bool poisonStat;
    public bool buffBat;
    public bool vulStat;
    public bool isEnabled; 
    public GameObject parentPlayer;

    public void Activate()
    {
        if (isEnabled)
        {

        newProjectile = Instantiate(arrowObj, parentPosition, instaPoint.transform.rotation);
        newProjectile.GetComponentInChildren<VSProjectile>().damage = fullDamage;
        newProjectile.GetComponent<VSProjectile>().parentPlayer = gameObject;
        newProjectile.GetComponent<VSProjectile>().vDura = vulnDura;
        stats.ChangeStamina(cost);
        anim.SetBool("Special 2", false);
        cDActive = true;
        canFire = false;
        StartCoroutine(Ongoing(cDown));
        }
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
        //Destroy(newProjectile);
        StopCoroutine(Ongoing(cDown));
    }

    // Use this for initialization
    void Start () {

        playerRefs = GetComponent<PlayerReferences>();
        rePlayer = playerRefs.rePlayer;
        playerControl = playerRefs.controller;
        anim = playerRefs.anim;
        pAttack = playerRefs.attack;
        parentPlayer = gameObject;
        vulnDura = 10; 


        vitalCanvas.enabled = false;
    }
	
	// Update is called once per frame
	void Update () {
        parentPosition = instaPoint.transform.position;
        stats = playerRefs.stats;
        fullDamage = baseDamage + (stats.CurrentAttack / 2);

        if (rePlayer.GetButtonDown("Special") && stats.CurrentStamina >= cost && cDActive == false)
        {
            anim.SetBool("Special 2", true);
            //Activate();
        }

        else
        {

        }

        if(canFire)
        {
            Activate();
        }
    }

    public void ShowMenu()
    {
        nameText.text = eName;
        attTex.text = "Att: " + eATT;
        intTex.text = "Int " + eInt;
        armTex.text = "Armor: " + eArm;
        wtTex.text = "WT: " + eWT;

        if(burnStat)
        {
            burnTog.isOn = true; 
        }

        else 
        {
            burnTog.isOn = false; 
        }

        if (stunStat)
        {
            stunTog.isOn = true;
        }

        else
        {
            stunTog.isOn = false;
        }

        if (poisonStat)
        {
            poisonTog.isOn = true;
        }

        else
        {
            poisonTog.isOn = false;
        }

        if (buffBat)
        {
            buffTog.isOn = true;
        }

        else
        {
            buffTog.isOn = false;
        }

        if (vulStat)
        {
            vulnTog.isOn = true;
        }

        else
        {
            vulnTog.isOn = false;
        }

        vitalCanvas.enabled = true;
        StartCoroutine(CloseMenu());
    }

    IEnumerator CloseMenu()
    {
        yield return new WaitForSeconds(30f);
        vitalCanvas.enabled = false;
        StopCoroutine(CloseMenu());
    }

    public void CanFire()
    {
        canFire = true;
    }

}
