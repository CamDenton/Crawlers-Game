using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;


public class StatusStates : MonoBehaviour, IStunnable, IKnockable, IExplosive, IBurnable, IPowerable, IPoisonable, IHealable {
    public bool stunnable;
    public bool flammable;
    public bool knockable;
    public bool buffable;
    public bool poisonable;
    public bool exposeable;
    public bool healable; 
    public bool isStunned;
    public bool isBurning;
    public bool isBuffed;
    public bool isPoisoned;
    public bool isVulnerable;
    public bool isHealing; 
    int pOldStat;
    int eOldStat;
    public Image stunImage;
    public Image burnImage;
    public Image poisonImage;
    public Image buffedImage;
    public Image vulnImage;
    public Image healImage; 
    public float burnCounter;
    public float poisonCounter;
    public float healCounter;
    public Transform parentObject;
    Vector3 playerPos;
    PlayerStats pStats; 
    EnemyStats eStats;
    Vector3 kbVelocity;
    CharacterController controller;
    PlayerMov playerMovement;
    EnemyRefs references;
    [SerializeField] private float friction = 5f;

    #region Stun System
    public void Stun(float duration)
    {
        if(stunnable == true)
        {
            Debug.Log("Stun Activated");
            if (gameObject.tag == "Player")
            {
                gameObject.GetComponent<CharacterController>().enabled = false;
            }

            else if (gameObject.tag == "Enemy")
            {
                Debug.Log("Enemy is Stunned");
                parentObject.GetComponent<NavMeshAgent>().enabled = false;
                isStunned = true; 
            }

            StartCoroutine(StunReturn(duration));
        }

        else
        {

        }
        
    }

    public IEnumerator StunReturn(float durationR)
    {
        Debug.Log("Coroutine Started");
        yield return new WaitForSeconds(durationR);

        if (gameObject.tag == "Player")
        {
            gameObject.GetComponent<CharacterController>().enabled = true;
        }

        else if (gameObject.tag == "Enemy")
        {
            parentObject.GetComponent<NavMeshAgent>().enabled = true;
            isStunned = false; 
        }

        StopCoroutine(StunReturn(durationR));

        
    }
    #endregion

    #region Knockback
    public void Knockback(float strength)
    {
        if (gameObject.tag == "Player")
        {
            gameObject.GetComponent<CharacterController>().Move(gameObject.GetComponent<CharacterController>().transform.forward * (-strength + pStats.Weight));
        }

        else if (gameObject.tag == "Enemy")
        {
            Vector3 trackForward = transform.forward;
            trackForward.y = 0f;
            Vector3 backDir = -trackForward.normalized;
            kbVelocity = backDir * (strength - eStats.Weight);
        }
    }
    #endregion

    #region Explosive

    public void Explode(float strength)
    {
       
        if (gameObject.tag == "Player")
        {
            gameObject.GetComponent<CharacterController>().Move(gameObject.GetComponent<CharacterController>().transform.forward * -strength);
        }

        else if (gameObject.tag == "Enemy")
        {
            Debug.Log("Enemy Should Explode");
            parentObject.GetComponent<Rigidbody>().AddExplosionForce(strength, parentObject.transform.position, 20, 10);
        }
    }

    #endregion


    #region Burn
    public void Burn(float duration, int power)
    {
        isBurning = true;
        burnCounter = duration; 
        Debug.Log("Burn duration is " + duration);
        StartCoroutine(Burning(duration, power)); 
    }

    public IEnumerator Burning(float durationR, int powerR)
    {
       for(int i=0; i < burnCounter; i++)
        {
            if (gameObject.tag == "Enemy")
            {
                gameObject.GetComponent<EnemyRefs>().stats.CurrentHealth = gameObject.GetComponent<EnemyRefs>().stats.CurrentHealth - powerR;
            }

            yield return new WaitForSeconds(1); 
        }

        isBurning = false;
        StopCoroutine(Burning(durationR, powerR));
    }

    #endregion

    #region Poison

    public void Poison(float duration, int power)
    {
        if(poisonable)
        {
            poisonCounter = duration;
            StartCoroutine(Curing(duration, power));
            isPoisoned = true; 
        }

        else
        {

        }
        
    }

    public IEnumerator Curing(float duration, int powerR)
    {
        for(int i=0; i < poisonCounter; i++)
        {
            if (gameObject.tag == "Enemy")
            {
               gameObject.GetComponent<EnemyRefs>().stats.CurrentHealth = gameObject.GetComponent<EnemyRefs>().stats.CurrentHealth - powerR;
            }

            yield return new WaitForSeconds(1);
        }

        isPoisoned = false; 
        StopCoroutine(Curing(duration, powerR));
    }

    #endregion

    #region Power Up

    public void PowerUp(float duration, int power, string[] stats)
    {
        if(gameObject.tag == "Player")
        {
            pOldStat = pStats.buffMod;
            Debug.Log("Old attack is " + pOldStat);
            pStats.BuffModifier(power);

            foreach (string stat in stats)
            {
                switch (stat)
                {
                    case "Attack":
                        pStats.ApplyAtkBuffMod();
                        break;

                    case "Intelligence":
                        pStats.ApplyInttBuffMod();
                        break;

                    case "Armor":
                        pStats.ApplyArmorBuffMod();
                        break;

                    case "Speed":
                        pStats.ApplySpeedBuffMod();
                        break;

                    default:
                        pStats.ApplyAtkBuffMod();
                        break;
                }
            }

            isBuffed = true; 

        }

        else if(gameObject.tag == "Enemy")
        {
            eOldStat = eStats.eAttack;
            eStats.eAttack += power;
        }

        StartCoroutine(PowerReturn(duration, stats));
    }

    public IEnumerator PowerReturn(float durationR, string[] stats)
    {
        yield return new WaitForSeconds(durationR);

        if(gameObject.tag == "Player")
        {
            pStats.BuffModifier(pOldStat);
            Debug.Log("Buff Mod is " + pStats.buffMod);
           

            foreach (string stat in stats)
            {
                switch (stat)
                {
                    case "Attack":
                        pStats.ApplyAtkBuffMod();
                        break;

                    case "Intelligence":
                        pStats.ApplyInttBuffMod();
                        break;

                    case "Armor":
                        pStats.ApplyArmorBuffMod();
                        break;

                    case "Speed":
                        pStats.ApplySpeedBuffMod();
                        break;

                    default:
                        pStats.ApplyAtkBuffMod();
                        break;
                }
            }
        }

        else if (gameObject.tag == "Enemy")
        {
            eStats.Attack = eOldStat;
        }

        Debug.Log("I am the attack from Power Return " + pStats.CurrentAttack);
        isBuffed = false; 
        StopCoroutine(PowerReturn(durationR, stats));
    }

    #endregion

    #region Vulnerable
    public void Exposed(float duration)
    {
        isVulnerable = true;
        StartCoroutine(Recovery(duration));
    }

    public IEnumerator Recovery(float durationR)
    {
        yield return new WaitForSeconds(durationR);
        isVulnerable = false;
        StopCoroutine(Recovery(durationR));
    }

    #endregion

    #region Healing
    public void Heal(float duration, int power)
    {
        if (healable)
        {
            healCounter = duration;
            StartCoroutine(Healing(duration, power));
            isHealing = true; 

        }
    }

    public IEnumerator Healing(float durationR, int powerR)
    {
        for(int i=0; i <= healCounter; i++)
        {
            if(gameObject.tag == "Player" && ((pStats.CurrentHealth + powerR) < pStats.MaxHealth))
            {
                pStats.CurrentHealth = pStats.CurrentHealth + powerR;
            }

            else if (gameObject.tag == "Player" && ((pStats.CurrentHealth + powerR) >= pStats.MaxHealth))
            {
                pStats.CurrentHealth = pStats.MaxHealth; 
            }

            yield return new WaitForSeconds(1);
        }

        isHealing = false;
        StopCoroutine(Healing(durationR, powerR));
    }
    #endregion


    // Use this for initialization
    void Start () {
        if (gameObject.tag == "Enemy")
        {
            eStats = gameObject.GetComponent<EnemyStats>();
            references = gameObject.GetComponent<EnemyRefs>();
        }

        if(gameObject.tag == "Player")
        {
            pStats = gameObject.GetComponent<PlayerStats>();
            playerMovement = gameObject.GetComponent<PlayerMov>();
        }

        controller = gameObject.GetComponent<CharacterController>();

       
    }
	
	// Update is called once per frame
	void Update () {
        parentObject = gameObject.transform.parent;

        if (kbVelocity.magnitude > 0.05f && gameObject.tag == "Player")
        {
            controller.Move(kbVelocity * Time.deltaTime);
            kbVelocity = Vector3.Lerp(kbVelocity, Vector3.zero, friction * Time.deltaTime);
            playerMovement.currentSpeed = 0;
        }

        else if(kbVelocity.magnitude > 0.05f && gameObject.tag == "Enemy")
        {
            controller.Move(kbVelocity * Time.deltaTime);
            kbVelocity = Vector3.Lerp(kbVelocity, Vector3.zero, friction * Time.deltaTime);
            references.agent.isStopped = true;
        }

        else
        {
            kbVelocity = Vector3.zero;
            if(gameObject.tag == "Enemy")
            {
                references.agent.isStopped = false;
            }
            
            
        }

        #region Effect UI Images
        /*if (isStunned)
        {
            stunImage.enabled = true; 
        }

        else
        {
            stunImage.enabled = false; 
        }

        if (isBurning)
        {
            burnImage.enabled = true;
        }

        else
        {
            burnImage.enabled = false; 
        }

        if (isPoisoned)
        {
            poisonImage.enabled = true; 
        }

        else
        {
            poisonImage.enabled = false; 
        }

        if (isBuffed)
        {
            buffedImage.enabled = true; 
        }

        else
        {
            buffedImage.enabled = false; 
        }

        if (isVulnerable)
        {
            vulnImage.enabled = true;
        }

        else
        {
            vulnImage.enabled = false;
        }

        /*if (isHealing)
        {
            healImage.enabled = true; 
        }

        else
        {
            healImage.enabled = false; 
        }*/

        #endregion

    }

    
}
