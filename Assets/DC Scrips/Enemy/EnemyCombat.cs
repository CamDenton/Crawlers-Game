using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using static GameFlow.GetPositionInPath;

public class EnemyCombat : MonoBehaviour {

    [SerializeField] private EnemyRefs reference;
    public float damageInt = 0;
    public Text attTex;
    public Text intTex;
    public Text armTex;
    public Text wtTex;
    float incomingDamage;
    public bool isHit = false;
    public bool isDead = false;
    [SerializeField] private Vector3 knockBackVelocity = Vector3.forward * 5;
    [SerializeField] private float friction = 5f;
    [SerializeField] private float knockForce = 30f;
    [SerializeField] private Vector3 trackForward;
    [SerializeField] private Vector3 backDir;


    private void Awake()
    {
        reference = gameObject.GetComponent<EnemyRefs>();
    }

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        reference.healthBar.maxValue = reference.stats.MaxHealth;
        reference.healthBar.value = reference.stats.CurrentHealth;
        damageInt = reference.stats.Attack;

        /*attTex.text = "Att: " + eStats.Attack.ToString();
        intTex.text = "Int: " + eStats.Intelligence.ToString();
        armTex.text = "Armor: " + eStats.Armor.ToString();
        wtTex.text = "WT: " + eStats.Weight.ToString();*/


        if (reference.stats.CurrentHealth <= 0 && isDead == false)
        {
            SendMessageUpwards("RemoveSpawn", SendMessageOptions.DontRequireReceiver);
            isDead = true;
            //EnemDeath();

        }

        if (knockBackVelocity.magnitude > 0.05f)
        {
            reference.agent.isStopped = true;
            reference.controller.Move(knockBackVelocity * Time.deltaTime);
            knockBackVelocity = Vector3.Lerp(knockBackVelocity, Vector3.zero, friction * Time.deltaTime);

        }

        else
        {
            reference.agent.isStopped = false;
            knockBackVelocity = Vector3.zero;
            isHit = false;
            //playerMovement.currentSpeed = playerMovement.speed;
        }
    }


    public void Hit(float damage, float knock)
    {
        if (!isDead)
        {
            //isHit = true;
            if (reference.status.isVulnerable)
            {
                incomingDamage = ((damage - reference.stats.Armor) * 2);
                reference.stats.CurrentHealth = reference.stats.CurrentHealth - incomingDamage;
            }

            else if (!reference.status.isVulnerable)
            {
                incomingDamage = damage - reference.stats.Armor;
                reference.stats.CurrentHealth = reference.stats.CurrentHealth - incomingDamage;
            }

            if(reference.stats.CurrentHealth > 0)
            {
                isHit = true;
            }

            else if(reference.stats.CurrentHealth <= 0)
            {
                isDead = true;
            }

            knockForce = knock;
            trackForward = transform.forward;
            trackForward.y = 0f;
            backDir = -trackForward.normalized;
            knockBackVelocity = backDir * knockForce;
            reference.enemyHitSound.Play();
            //agent.Move(agent.transform.forward * -3); 
            Debug.Log("Enemy hit with damage " + incomingDamage);
        }

        else { }
        

    }


    public void Separate()
    {
        reference.agent.Move(reference.agent.transform.right * -8);
    }

    public void EnemDeath()
    {
        
        reference.enemyDeathSound.Play();
        reference.movement.Rest();
        Destroy(transform.gameObject, 1);
    }
   
}
