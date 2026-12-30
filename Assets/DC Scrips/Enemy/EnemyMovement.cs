using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour {
    GameObject player;
    float playerX;
    float playerZ;
    public bool playerDetected;
    public Vector3 playerPos;
    public Vector3 distanceToPlayer;
    [SerializeField] private float distanceSqr;
    CharacterController controller;
    public AudioSource spriteNotice;
    [SerializeField] private EnemyRefs reference;
    [SerializeField] private float closePlayerRange;
    public bool canMove;


    // Use this for initialization
    private void Awake()
    {
        reference = gameObject.GetComponentInParent<EnemyRefs>();
    }
    void Start () {
        spriteNotice = GetComponent<AudioSource>();
        canMove = true;

    }
	
	// Update is called once per frame
	void Update ()
    {
        
        
		/*if (playerDetected == false)
        {
            Rest();
        }

        else if (playerDetected == true && !damageScr.isDead)
        {
            Approach();
        }*/
 
    }

    void OnTriggerEnter (Collider coll)
    {
        if (coll.gameObject.CompareTag("Player") && !coll.gameObject.GetComponent<PlayerReferences>().status.isCloaked)
        {
            playerDetected = true;
            player = coll.gameObject;
            spriteNotice.Play();
        }
    }

    private void OnTriggerStay(Collider coll)
    {
        if (coll.gameObject.CompareTag("Player") && !coll.gameObject.GetComponent<PlayerReferences>().status.isCloaked)
        {
            playerDetected = true;
            player = coll.gameObject;
            
        }

        else if (coll.gameObject.CompareTag("Player") && coll.gameObject.GetComponent<PlayerReferences>().status.isCloaked)
        {
            playerDetected = false;
        }
    }

    void OnTriggerExit (Collider coll)
    {
        if (coll.gameObject.CompareTag("Player"))
        {
            playerDetected = false;
            
        }
    }

    public void Approach ()
    {
        if (canMove)
        {
            reference.agent.isStopped = false;
            playerPos = player.transform.position;
            playerX = player.transform.position.x;
            playerZ = player.transform.position.z;
            //transform.position = Vector3.MoveTowards(transform.position, playerPos, speed * Time.deltaTime);
            transform.LookAt(playerPos, Vector3.up);
            reference.agent.destination = playerPos;
            distanceToPlayer = transform.position - playerPos;
            distanceSqr = distanceToPlayer.sqrMagnitude;
        }
    }

    public void Rest ()
    {
        reference.agent.isStopped = true;
    }

    public void UpdateSpeed()
    {
        if (canMove)
        {
            reference.agent.speed = reference.stats.Speed;
            playerPos = player.transform.position;
            playerX = player.transform.position.x;
            playerZ = player.transform.position.z;
            transform.LookAt(playerPos, Vector3.up);
            reference.agent.destination = playerPos;
            distanceToPlayer = transform.position - playerPos;
            distanceSqr = distanceToPlayer.sqrMagnitude;
        }
    }

    public bool ClosetoPlayer()
    {
        return distanceSqr <= closePlayerRange && playerDetected;
    }
}
