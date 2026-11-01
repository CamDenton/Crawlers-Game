using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAttack : MonoBehaviour
{
    public int AttackInt;
    Animator anim;
    public bool hasHit = false;
    public EnemyRefs references;
    public string currentEffect = null;
    public float effectDuration;
    public float effectStrength;
    public int effectDamage;
    public AudioSource swingSound;
    public bool canAttack;

    // Use this for initialization
    void Start()
    {
        anim = gameObject.GetComponentInParent<Animator>();
        references = gameObject.GetComponentInParent<EnemyRefs>();
        canAttack = false;
    }

    // Update is called once per frame
    void Update()
    {

        AttackInt = references.combat.damageInt;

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

    public void ChangeEffectDamage(int damamge)
    {
        effectDamage = damamge;
    }

    void OnTriggerEnter(Collider coll)
    {
        Debug.Log(coll + " " + coll.tag);

        if (coll.gameObject.tag == "Player" && hasHit == true)

        {

            //coll.gameObject.SendMessage("Hit", AttackInt, SendMessageOptions.DontRequireReceiver);
            coll.gameObject.GetComponent<PlayerCombat>().Hit(AttackInt);

            Debug.Log(coll + " " + coll.gameObject.name);
            Debug.Log(currentEffect);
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
