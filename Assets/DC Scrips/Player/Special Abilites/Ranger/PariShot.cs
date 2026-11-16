using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PariShot : MonoBehaviour, Special {

    public string specialButton = string.Empty;
    public float cost = 50;
    public GameObject arrowObj;
    public float baseDamage = 10;
    public float fullDamage;
    public float cDown = 3;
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

    public void Activate()
    {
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

        newProjectile = Instantiate(arrowObj, parentPosition, instaPoint.transform.rotation);
        newProjectile.GetComponentInChildren<PSProjectile>().damage = fullDamage;
        newProjectile.GetComponentInChildren<PSProjectile>().currentEffect = currentEffect;
        newProjectile.GetComponentInChildren<PSProjectile>().effectDuration = effectDuration;
        newProjectile.GetComponentInChildren<PSProjectile>().effectStrength = effectStrength;
        newProjectile.GetComponentInChildren<PSProjectile>().effectDamage = effectDamage;
        anim.SetBool("Special 1", false);
        cDActive = true;
        StartCoroutine(Ongoing(cDown));
    }

    public void Cancel()
    {
        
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
        playerControl = gameObject.GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
        pAttack = GetComponentInChildren<PlayerAttack>();

        if (gameObject.GetComponent<PlayerMov>() && isEnabled)
        {
            specialButton = "SpecialP1";
        }

        else if (gameObject.GetComponent<PlayerMovP2>() && isEnabled)
        {
            specialButton = "SpecialP2";
        }
    }
	
	// Update is called once per frame
	void Update () {
        parentPosition = instaPoint.transform.position;
        stats = gameObject.GetComponent<PlayerStats>();
        fullDamage = baseDamage + (stats.CurrentAttack / 2);

        if (Input.GetButtonDown(specialButton) && stats.CurrentStamina >= cost && cDActive == false)
        {
            anim.SetBool("Special 1", true);
            //Activate();
        }

        else
        {

        }
    }
}
