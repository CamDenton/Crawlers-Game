using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Rewired;

public class WaveBreak : MonoBehaviour, Special {

    public string specialButton = string.Empty;
    public float cost = 50;
    public GameObject waveObj;
    public float baseDamage = 10;
    public float fullDamage; 
    public float cDown = 3;
    public bool cDActive = false;
    Vector3 parentPosition;
    public GameObject instaPoint;
    public PlayerStats stats;
    public Vector3 instOffset;
    CharacterController playerControl;
    GameObject newProjectile;
    public Animator anim;
    public bool isEnabled = false;

    public int playerID;
    public GameObject pidArray;
    public Player rePlayer;
    public PlayerIdArrays ids;
    public Vector3 moveVector;


    public void Activate()
    {
        if(isEnabled == true)
        {

        newProjectile = Instantiate(waveObj, parentPosition + instOffset, instaPoint.transform.rotation);
        newProjectile.GetComponentInChildren<WBProjectile>().damage = fullDamage;
        anim.SetBool("Special 2", false);
        stats.ChangeStamina(cost);
        cDActive = true;
        StartCoroutine(Ongoing(cDown));

        }
    }

    public void Cancel()
    {
       
    }

    public IEnumerator Ongoing(float cooldown)
    {
        yield return new WaitForSeconds(cooldown);
        cDActive = false;
        Debug.Log("Cooldown is" + " " + cDActive);
        Destroy(newProjectile);
        StopCoroutine(Ongoing(cooldown));
    }

    // Use this for initialization
    void Start () {
        
        playerControl = gameObject.GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
        pidArray = GameObject.Find("PlayerIdArray");
        ids = pidArray.GetComponent<PlayerIdArrays>();
        playerID = ids.playerIDs[0];
        rePlayer = ReInput.players.GetPlayer(playerID);

    }
	
	// Update is called once per frame
	void Update () {
        parentPosition = instaPoint.transform.position;
        stats = gameObject.GetComponent<PlayerStats>();
        fullDamage = baseDamage + (stats.playerFinalDmg);

        if (rePlayer.GetButton("Special") && stats.CurrentStamina >= cost && cDActive == false && isEnabled == true)
        {
            anim.SetBool("Special 2", true);
        }

        else
        {

        }
    }
}
