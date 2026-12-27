using Rewired;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RFW : MonoBehaviour, Special {

    [SerializeField] PlayerReferences playerRefs;
    public float cost = 50;
    public float rallyPower = 0;
    public float cooldown = 90;
    public float radius = 0;
    public bool cDActive = false;
    public float campDuration = 0;
    public GameObject frontOfPlayer;
    Vector3 instaPoint; 
    Vector3 playerV;
    Vector3 playerV_2;
    CharacterController playerController;
    public PlayerStats stats;
    public GameObject campObject; 
    public GameObject effect;
    public GameObject newProjectile;
    public LayerMask layer;
    public Animator anim;
    public bool isEnabled = false;
    Player rePlayer;

    public void Activate()
    {
        if(isEnabled)
        {

        Debug.Log("Action Start");
        newProjectile = Instantiate(campObject, instaPoint, frontOfPlayer.transform.rotation);
            newProjectile.GetComponent<CampfireEffect>().campDuration = campDuration;
            newProjectile.GetComponent<CampfireEffect>().buffAmount = rallyPower;
        anim.SetBool("Special 4", false);
        stats.ChangeStamina(cost);
        cDActive = true;
        StartCoroutine(Ongoing(cooldown));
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
        StopCoroutine(Ongoing(cooldown));
    }

    // Use this for initialization
    void Start () {
        playerRefs = GetComponent<PlayerReferences>();
        rePlayer = playerRefs.rePlayer;
        playerController = playerRefs.controller;
        anim = playerRefs.anim;


    }
	
	// Update is called once per frame
	void Update () {
        playerV = transform.position + playerController.center;
        playerV_2 = transform.position;
        stats = gameObject.GetComponent<PlayerStats>();
        instaPoint = frontOfPlayer.transform.position; 

        Debug.Log("Current Attack is " + stats.CurrentAttack);
        Debug.Log("Enabled script is " + isEnabled);
        rallyPower = stats.CurrentAttack / 2;

        if (rePlayer.GetButtonDown("Special") && stats.CurrentStamina >= cost && cDActive == false && isEnabled)
        {
            Debug.Log("Conditions Met");
            anim.SetBool("Special 4", true);
            //Activate();

        }
    }

}

