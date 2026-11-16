using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Rewired;

public class ArcanaOveroad : MonoBehaviour, Special {

    public string specialButton = string.Empty;
    public float cost = 70;
    public GameObject aObj;
    public float baseDamage = 10;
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

    public string currentEffect = null;
    public float effectDuration;
    public float effectStrength;
    public float effectDamage;

    public int playerID;
    public GameObject pidArray;
    public Player rePlayer;
    public PlayerIdArrays ids;

    public void Activate()
    {
        RaycastHit hit;
        Physics.Raycast(parentPosition, instaPoint.transform.forward, out hit, 1000, layer);
        specialSlot = Random.Range(1, 5);

        switch (specialSlot)
        {
            case 1:
                currentEffect = "Stun";
                effectDuration = 5;
                break;

            case 2:
                currentEffect = "Knockback";
                effectStrength = 20;
                break;

            case 3:
                currentEffect = "Burn";
                effectDuration = 5;
                break;

            case 4:
                currentEffect = "Poison";
                effectDuration = 5;
                effectDamage = 5;
                break;

        }
        Debug.Log("Current Effect is " + currentEffect);

        newProjectile = Instantiate(aObj, parentPosition, instaPoint.transform.rotation);
        newProjectile.GetComponentInChildren<AOProjectile>().damage = fullDamage;
        newProjectile.GetComponentInChildren<AOProjectile>().endLocation = hit.point;
        newProjectile.GetComponentInChildren<AOProjectile>().currentEffect = currentEffect;
        newProjectile.GetComponentInChildren<AOProjectile>().effectDuration = effectDuration;
        newProjectile.GetComponentInChildren<AOProjectile>().effectStrength = effectStrength;
        newProjectile.GetComponentInChildren<AOProjectile>().effectDamage = effectDamage;
        stats.ChangeMana(cost);
        anim.SetBool("Special", false);
        cDActive = true;
        StartCoroutine(Ongoing(cDown));
    }

    public void Cancel()
    {
        throw new System.NotImplementedException();
    }

    public IEnumerator Ongoing(float cooldown)
    {
        baseDamage++;
        yield return new WaitForSeconds(cDown);
        cDActive = false;
        Debug.Log("Cooldown is" + " " + cDActive);
        //Destroy(newProjectile);
        StopCoroutine(Ongoing(cDown));
    }

    // Use this for initialization
    void Start () {
        playerControl = gameObject.GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
        pAttack = GetComponentInChildren<PlayerAttack>();

        pidArray = GameObject.Find("PlayerIdArray");
        ids = pidArray.GetComponent<PlayerIdArrays>();
        playerID = ids.playerIDs[0];
        rePlayer = ReInput.players.GetPlayer(playerID);

        if (gameObject.GetComponent<PlayerMov>() && isEnabled)
        {
            specialButton = "SpecialP1";
        }

        else if (gameObject.GetComponent<PlayerMovP2>() && isEnabled)
        {
            specialButton = "SpecialP2";
        }

        Debug.Log(specialButton);
        Debug.Log("isEnabled? " + isEnabled); 
    }
	
	// Update is called once per frame
	void Update () {
        parentPosition = instaPoint.transform.position;
        stats = gameObject.GetComponent<PlayerStats>();
        fullDamage = baseDamage + (stats.CurrentIntelligence * 2);

        if (rePlayer.GetButton("Special") && stats.CurrentMana >= cost && cDActive == false)
        {
            anim.SetBool("Special", true);
            //Activate();
        }

        else
        {

        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(instaPoint.transform.position, instaPoint.transform.TransformDirection(Vector3.forward) * 1000);
    }

}



