using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;


public class StatusStates : MonoBehaviour, IStunnable, IKnockable, IExplosive, IBurnable, IPowerable, IDebuffable, IPoisonable, IHealable, IFreezeable, ICloakable {
    public bool stunnable;
    public bool flammable;
    public bool freezeable;
    public bool knockable;
    public bool buffable;
    public bool debuffable;
    public bool cloakable;
    public bool poisonable;
    public bool exposeable;
    public bool healable; 
    public bool isStunned;
    public bool isBurning;
    public bool isFrozen;
    public bool isBuffed;
    public bool isDebuffed;
    public bool isPoisoned;
    public bool isVulnerable;
    public bool isHealing; 
    float playerBuffStat;
    float enemyBuffStat;
    public Image stunImage;
    public Image burnImage;
    public Image poisonImage;
    public Image buffedImage;
    public Image vulnImage;
    public Image healImage; 
    public float burnCounter;
    public float poisonCounter;
    public float healCounter;
    Vector3 playerPos;
    PlayerStats pStats; 
    EnemyStats eStats;
    Vector3 kbVelocity;
    CharacterController controller;
    PlayerMov playerMovement;
    EnemyRefs references;
    [SerializeField] private float friction = 5f;

    #region Stun
    public void Stun(float duration)
    {
        if(stunnable)
        {
            Debug.Log("Stun Activated");
            if (gameObject.tag == "Player")
            {
                gameObject.GetComponent<CharacterController>().enabled = false;
            }

            else if (gameObject.tag == "Enemy")
            {
                Debug.Log("Enemy is Stunned");
                gameObject.GetComponent<NavMeshAgent>().enabled = false;
                isStunned = true; 
            }

            StartCoroutine(StunReturn(duration));
        }

        else
        {
            return;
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
            gameObject.GetComponent<NavMeshAgent>().enabled = true;
            isStunned = false; 
        }

        StopCoroutine(StunReturn(durationR));

        
    }
    #endregion

    #region Knockback
    public void Knockback(float strength)
    {
        if (knockable)
        {
            if (gameObject.tag == "Player")
            {
                Vector3 trackForward = transform.forward;
                trackForward.y = 0f;
                Vector3 backDir = -trackForward.normalized;
                kbVelocity = backDir * (strength - pStats.Weight);
            }

            else if (gameObject.tag == "Enemy")
            {
                Vector3 trackForward = transform.forward;
                trackForward.y = 0f;
                Vector3 backDir = -trackForward.normalized;
                kbVelocity = backDir * (strength - eStats.Weight);
            }
        }

        else
        {
            return;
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
            gameObject.GetComponent<Rigidbody>().AddExplosionForce(strength, gameObject.transform.position, 20, 10);
        }
    }

    #endregion


    #region Burn
    public void Burn(float duration, float power)
    {
        if (flammable)
        {
            isBurning = true;
            burnCounter = duration;
            Debug.Log("Burn duration is " + duration);
            StartCoroutine(Burning(duration, power));
        }

        else
        {
            return;
        }
         
    }

    public void BurnContinuous(float power)
    {
        if (flammable)
        {
            isBurning = true;
            StartCoroutine(Burning(999, power));
        }

        else
        {
            return;
        }
        
    }

    public IEnumerator Burning(float durationR, float powerR)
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

    public void Freeze(float duration)
    {
        isFrozen = false;
        StartCoroutine(Unfreeze(duration));
    }

    public IEnumerator Unfreeze(float durationR)
    {
        for (int i = 0; i < durationR; i++)
        {
            if (gameObject.tag == "Player")
            {
                playerMovement.currentSpeed = 0;
            }

            if (gameObject.tag == "Enemy")
            {
                references.agent.isStopped = true;
            }

            yield return new WaitForSeconds(1);
        }

        isFrozen = false;
        if (gameObject.tag == "Player")
        {
            playerMovement.currentSpeed = playerMovement.speed;
        }

        if (gameObject.tag == "Enemy")
        {
            references.agent.isStopped = false;
        }
        StopCoroutine(Unfreeze(durationR));
    }

    #region Poison

    public void Poison(float duration, float power)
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

    public void PoisonContinuous(float power)
    {
        StartCoroutine(Curing(999, power));
        isPoisoned = true;
    }

    public IEnumerator Curing(float duration, float powerR)
    {
        for(int i=0; i < poisonCounter; i++)
        {
            if (gameObject.tag == "Enemy")
            {
               gameObject.GetComponent<EnemyRefs>().stats.CurrentHealth = 
               gameObject.GetComponent<EnemyRefs>().stats.CurrentHealth - 
               gameObject.GetComponent<EnemyRefs>().stats.CurrentHealth * (powerR * 0.1f);
            }

            yield return new WaitForSeconds(1);
        }

        isPoisoned = false; 
        StopCoroutine(Curing(duration, powerR));
    }

    #endregion

    #region Power Up

    public void PowerUp(float duration, float power, string[] stats)
    {
        if(gameObject.tag == "Player")
        {
            playerBuffStat = power;
            Debug.Log("Old attack is " + playerBuffStat);
            pStats.BuffModifier(power);

            foreach (string stat in stats)
            {
                switch (stat)
                {
                    case "Attack":
                        pStats.ApplyAtkBuffMod(power);
                        break;

                    case "Intelligence":
                        pStats.ApplyInttBuffMod(power);
                        break;

                    case "Armor":
                        pStats.ApplyArmorBuffMod(power);
                        break;

                    case "Speed":
                        pStats.ApplySpeedBuffMod(power);
                        break;

                    default:
                        pStats.ApplyAtkBuffMod(power);
                        break;
                }
            }

            isBuffed = true; 

        }

        else if(gameObject.tag == "Enemy")
        {
            enemyBuffStat = eStats.eAttack;
            eStats.eAttack += power;
        }

        StartCoroutine(PowerReturn(duration, stats));
    }

    public void PowerUpContinuous(float power, string[] stats)
    {
        if (gameObject.tag == "Player")
        {
            playerBuffStat = power;
            Debug.Log("Old attack is " + playerBuffStat);
            pStats.BuffModifier(power);

            foreach (string stat in stats)
            {
                switch (stat)
                {
                    case "Attack":
                        pStats.ApplyAtkBuffMod(power);
                        break;

                    case "Intelligence":
                        pStats.ApplyInttBuffMod(power);
                        break;

                    case "Armor":
                        pStats.ApplyArmorBuffMod(power);
                        break;

                    case "Speed":
                        pStats.ApplySpeedBuffMod(power);
                        break;

                    default:
                        pStats.ApplyAtkBuffMod(power);
                        break;
                }
            }

            isBuffed = true;

        }

        else if (gameObject.tag == "Enemy")
        {
            enemyBuffStat = eStats.eAttack;
            eStats.eAttack += power;
        }

        StartCoroutine(PowerReturn(999, stats));
    }

    public IEnumerator PowerReturn(float durationR, string[] stats)
    {
        yield return new WaitForSeconds(durationR);

        if(gameObject.tag == "Player")
        {
            pStats.BuffModifier(playerBuffStat);
            Debug.Log("Buff Mod is " + pStats.buffMod);
           

            foreach (string stat in stats)
            {
                switch (stat)
                {
                    case "Attack":
                        pStats.RemoveAtkBuffMod(playerBuffStat);
                        break;

                    case "Intelligence":
                        pStats.RemoveInttBuffMod(playerBuffStat);
                        break;

                    case "Armor":
                        pStats.RemoveArmorBuffMod(playerBuffStat);
                        break;

                    case "Speed":
                        pStats.RemoveSpeedBuffMod(playerBuffStat);
                        break;

                    default:
                        pStats.RemoveAtkBuffMod(playerBuffStat);
                        break;
                }
            }
        }

        else if (gameObject.tag == "Enemy")
        {
            eStats.Attack = enemyBuffStat;
        }

        Debug.Log("I am the attack from Power Return " + pStats.CurrentAttack);
        isBuffed = false; 
        StopCoroutine(PowerReturn(durationR, stats));
    }

    #endregion

    public void Debuff(float duration, float power, string[] stats)
    {
        if (gameObject.tag == "Player")
        {
            playerBuffStat = power;
            Debug.Log("Old attack is " + playerBuffStat);
            pStats.DebuffModifier(power);

            foreach (string stat in stats)
            {
                switch (stat)
                {
                    case "Attack":
                        pStats.ApplyAtkDebuffMod(power);
                        break;

                    case "Intelligence":
                        pStats.ApplyInttDebuffMod(power);
                        break;

                    case "Armor":
                        pStats.ApplyArmorDebuffMod(power);
                        break;

                    case "Speed":
                        pStats.ApplySpeedDebuffMod(power);
                        break;

                    default:
                        pStats.ApplyAtkDebuffMod(power);
                        break;
                }
            }

            isBuffed = true;
        }
        
        else if (gameObject.tag == "Enemy")
        {
            enemyBuffStat = eStats.eAttack;
            eStats.eAttack -= power;
        }

        StartCoroutine(Rebuff(duration, stats));
    }

    public void DeBuffContinuous(float power, string[] stats)
    {
        if (gameObject.tag == "Player")
        {
            playerBuffStat = power;
            Debug.Log("Old attack is " + playerBuffStat);
            pStats.DebuffModifier(power);

            foreach (string stat in stats)
            {
                switch (stat)
                {
                    case "Attack":
                        pStats.ApplyAtkDebuffMod(power);
                        break;

                    case "Intelligence":
                        pStats.ApplyInttDebuffMod(power);
                        break;

                    case "Armor":
                        pStats.ApplyArmorDebuffMod(power);
                        break;

                    case "Speed":
                        pStats.ApplySpeedDebuffMod(power);
                        break;

                    default:
                        pStats.ApplyAtkDebuffMod(power);
                        break;
                }
            }

            isBuffed = true;
        }

        else if (gameObject.tag == "Enemy")
        {
            enemyBuffStat = eStats.eAttack;
            eStats.eAttack -= power;
        }

        StartCoroutine(Rebuff(999, stats));
    }

    public IEnumerator Rebuff(float durationR, string[] stats)
    {
        yield return new WaitForSeconds(durationR);

        if (gameObject.tag == "Player")
        {
            pStats.BuffModifier(playerBuffStat);
            Debug.Log("Buff Mod is " + pStats.buffMod);


            foreach (string stat in stats)
            {
                switch (stat)
                {
                    case "Attack":
                        pStats.RemoveAtkDebuffMod(playerBuffStat);
                        break;

                    case "Intelligence":
                        pStats.RemoveInttDebuffMod(playerBuffStat);
                        break;

                    case "Armor":
                        pStats.RemoveArmorDebuffMod(playerBuffStat);
                        break;

                    case "Speed":
                        pStats.RemoveSpeedDebuffMod(playerBuffStat);
                        break;

                    default:
                        pStats.RemoveAtkDebuffMod(playerBuffStat);
                        break;
                }
            }
        }

        else if (gameObject.tag == "Enemy")
        {
            eStats.Attack += enemyBuffStat;
        }

        Debug.Log("I am the attack from Power Return " + pStats.CurrentAttack);
        isBuffed = false;
        StopCoroutine(PowerReturn(durationR, stats));
    }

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
    public void Heal(float duration, float power)
    {
        if (healable)
        {
            healCounter = duration;
            StartCoroutine(Healing(duration, power));
            isHealing = true; 

        }
    }

    public IEnumerator Healing(float durationR, float powerR)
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

    public void Cloak(float duration)
    {
        throw new System.NotImplementedException();
    }

    public IEnumerator Visible(float durationV)
    {
        throw new System.NotImplementedException();
    }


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
