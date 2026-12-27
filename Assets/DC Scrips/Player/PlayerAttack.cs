using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;


public class PlayerAttack : MonoBehaviour {
    [SerializeField] PlayerReferences playerRefs;
    public float attackF;
    Animator anim;
    public bool hasHit = false;
    public float currentAttackNumber;
    public PlayerStats stats;
    public string currentEffect = null; 
    public float effectDuration;
    public float effectStrength;
    public float effectDamage;
    public float knockForce;
    public AudioSource swingSound;
   
	// Use this for initialization
	void Start () {
        playerRefs = GetComponentInParent<PlayerReferences>();
        anim = playerRefs.anim;
        stats = playerRefs.stats;
	}
	
	// Update is called once per frame
	void Update () {

        attackF = stats.playerFinalDmg;
        

    }



    public void Hit()
    {

        swingSound.Play();
        hasHit = true;
        Debug.Log("hasHit = " + hasHit);

    }



   public void AEnd()
    {
        hasHit = false;
        Debug.Log("hasHit = " + hasHit);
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

    void OnTriggerEnter(Collider coll)
    {

        if (coll.gameObject.tag == "Enemy" && hasHit == true)

        {

            //coll.gameObject.SendMessage("Hit", AttackInt, SendMessageOptions.DontRequireReceiver);
            coll.gameObject.GetComponent<EnemyCombat>().Hit(attackF, knockForce);

            Debug.Log(coll + " " + coll.gameObject.name);
            Debug.Log(currentEffect + " " + knockForce);
            switch (currentEffect)
            {
                case "Stun":
                    coll.gameObject.GetComponent<StatusStates>().Stun(effectDuration); 
                    break;

                case "Knockback":
                    coll.gameObject.GetComponent<StatusStates>().Knockback(effectStrength); 
                    break;

                case "Burn":
                    coll.gameObject.GetComponent<StatusStates>().Burn(effectDuration, effectDamage); 
                    break;

                case "Poison":
                    coll.gameObject.GetComponent<StatusStates>().Poison(effectDuration, effectDamage);
                    break;

                case "Exposed":
                    coll.gameObject.GetComponent<StatusStates>().Exposed(effectDuration);
                    break;

                default:
                    break;
            }

            Debug.Log("Trigger Hit");
            AEnd();

        }
            

    }

}


