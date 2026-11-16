using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImplosiveArrow : MonoBehaviour, Special {

    public string specialButton = string.Empty;
    public float cost = 100;
    public GameObject arrowObj;
    public float baseDamage = 0;
    public float fullDamage;
    public float cDown = 10;
    public bool cDActive = false;
    public bool isEnabled = true; 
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

    public void Activate()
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
        StartCoroutine(Ongoing(cDown));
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
            anim.SetBool("Special 3", true);
            //Activate();
        }

        else
        {

        }
    }

    
}
