using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;


public class PlayerRangedAttack : MonoBehaviour {

    public float attackF;
    Animator anim;
    public bool canFire; 
    public bool hasFired = false;
    public float currentAttackNumber;
    Vector3 parentPosition;
    [SerializeField]Vector3 hitLocation;
    public GameObject projectile;
    public GameObject instaPoint;
    [SerializeField] Vector3 instaPointFwd;
    public PlayerStats stats;
    GameObject newProjectile;
    public LayerMask layer; 
    public string currentEffect = null;
    public float effectDuration;
    public float effectStrength;
    public float effectDamage;
    public AudioSource swingSound;
    [SerializeField] float knockForce;


    // Use this for initialization
    void Start()
    {
        anim = gameObject.GetComponentInParent<Animator>();
        swingSound = GetComponent<AudioSource>();

    }

    // Update is called once per frame
    void Update()
    {
        parentPosition = instaPoint.transform.position;
        stats = gameObject.GetComponent<PlayerStats>();
        attackF = stats.playerFinalDmg;
        Debug.Log(hasFired);
        Debug.Log(attackF);
        if (canFire)
        {
            Fire();
        }

    }


    public void Fire()
    {
        RaycastHit hit;
        
        instaPointFwd = instaPoint.transform.forward;
        instaPointFwd.y = 0;
        Vector3 iPFlatFwd = instaPointFwd.normalized;
        Physics.Raycast(instaPoint.transform.position, iPFlatFwd, out hit, 1000, layer);
        hitLocation = hit.point;
        swingSound.Play();
        newProjectile = Instantiate(projectile, parentPosition, instaPoint.transform.rotation);
        newProjectile.GetComponent<StandardProjectile>().endLocation = hitLocation;
        newProjectile.GetComponent<StandardProjectile>().damage = attackF;
        newProjectile.GetComponent<StandardProjectile>().currentEffect = currentEffect;
        newProjectile.GetComponent<StandardProjectile>().effectDuration = effectDuration;
        newProjectile.GetComponent<StandardProjectile>().effectStrength = effectStrength;
        newProjectile.GetComponent<StandardProjectile>().effectDamage = effectDamage;
        newProjectile.GetComponent<StandardProjectile>().knock = knockForce;
        canFire = false;


    }

    public void RangedAttackComboHandler(bool lastHit)
    {
        if(!lastHit)
        {
            knockForce = 1f;
        }

        else if (lastHit)
        {
            knockForce = 15f;
        }

        canFire = true;

    }

    public void AEnd()
    {
        
    }

    public void ChangeEffect(string effect)
    {
        currentEffect = effect;
    }

    public void ChangeDuration(float duration)
    {
        effectDuration = duration;
    }

    public void ChangeEffectStrength(float strength)
    {
        effectStrength = strength;
    }

    public void ChangeEffectDamage(float damage)
    {
        effectDamage = damage;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(instaPoint.transform.position, instaPoint.transform.TransformDirection(Vector3.forward) * 1000);
        Gizmos.DrawSphere(hitLocation, 0.5f);
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(instaPoint.transform.position, 0.5f);
    }

}
