using Rewired;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImplosiveArrow : MonoBehaviour, Special {

    [SerializeField] PlayerReferences playerRefs;
    public float cost = 100;
    public GameObject arrowObj;
    public float baseDamage = 0;
    public float fullDamage;
    public float cDown = 10;
    public bool cDActive = false;
    public bool isEnabled = true;
    [SerializeField] bool canFire;
    Vector3 parentPosition;
    public GameObject instaPoint;
    public PlayerStats stats;
    public Vector3 instOffset;
    CharacterController playerControl;
    GameObject newProjectile;
    public Animator anim;
    PlayerAttack pAttack;
    public AudioSource activateSound;
    public LayerMask layer;
    Player rePlayer;

    public void Activate()
    {
        if (isEnabled)
        {
        activateSound.Play();
        RaycastHit hit;
        Physics.Raycast(parentPosition, instaPoint.transform.forward, out hit, 1000, layer);
        newProjectile = Instantiate(arrowObj, parentPosition, instaPoint.transform.rotation);
        newProjectile.GetComponentInChildren<ImplodeEffect>().endLocation = hit.point; 
        newProjectile.GetComponentInChildren<ImplodeEffect>().atkPower = fullDamage;
        stats.ChangeStamina(cost);
        anim.SetBool("Special 3", false);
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
        yield return new WaitForSeconds(cooldown);
        cDActive = false;
        Debug.Log("Cooldown is" + " " + cDActive);
        //Destroy(newProjectile);
        StopCoroutine(Ongoing(cooldown));
    }

    // Use this for initialization
    void Start () {
        playerRefs = GetComponent<PlayerReferences>();
        rePlayer = playerRefs.rePlayer;
        playerControl = playerRefs.controller;
        anim = playerRefs.anim;
        pAttack = playerRefs.attack;

    }
	
	// Update is called once per frame
	void Update () {
        parentPosition = instaPoint.transform.position;
        stats = playerRefs.stats;
        fullDamage = baseDamage + (stats.CurrentAttack / 2);

        if (rePlayer.GetButtonDown("Special") && stats.CurrentStamina >= cost && cDActive == false)
        {
            anim.SetBool("Special 3", true);
            //Activate();
        }

        else
        {

        }

        if (canFire)
        {
            Activate();
        }
    }

    public void CanFire()
    {
        canFire = true;
    }


}
