using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class EnemyRefs : MonoBehaviour
{
    public EnemyAnim eAnimScript;
    public EnemyStats stats;
    public EnemyMovement movement;
    public EnemyDamage damage;
    public EnemyCombat combat;
    public NavMeshAgent agent;
    public Animator anim;
    public CharacterController controller;
    public EnemyAttack attack;
    public AudioSource detectSound;
    public AudioSource enemyHitSound;
    public AudioSource enemyDeathSound;
    public StatusStates status;
    public Slider healthBar;
    public float attackNumber; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        eAnimScript = gameObject.GetComponent<EnemyAnim>();
        stats = gameObject.GetComponent<EnemyStats>();
        movement = gameObject.GetComponentInChildren<EnemyMovement>();
        damage = gameObject.GetComponent<EnemyDamage>();
        combat = gameObject.GetComponent<EnemyCombat>();
        agent = gameObject.GetComponent<NavMeshAgent>();
        anim = gameObject.GetComponent<Animator>();
        controller = gameObject.GetComponent<CharacterController>();
        attack = gameObject.GetComponentInChildren<EnemyAttack>();
        detectSound = gameObject.GetComponentInChildren<AudioSource>();
        enemyHitSound = gameObject.GetComponentInChildren<AudioSource>();
        enemyDeathSound = gameObject.GetComponentInChildren<AudioSource>();
        status = gameObject.GetComponent<StatusStates>();
        

    }
    void Start()
    {
         
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
