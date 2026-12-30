using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Rewired; 

public class playerAnim : PlayerAnimBase {
    Animator anim;
    public string currentAnimationClip;
    public PlayerReferences playerRefs;
    public int playerID; 
    public PlayerAttack attack;
    public PlayerRangedAttack rangedAttack;
    public PlayerStats stats;
    public PlayerIdArrays ids;
    public GameObject pidArray; 
    public Player rePlayer; 
    TrailRenderer attackTrail;
    public Vector3 moveVector;
    PlayerCombat playerCombat;
    [SerializeField] private CharacterController controller;


    // Use this for initialization
    void Start () {
        playerRefs = GetComponent<PlayerReferences>();
        anim = playerRefs.anim;
        attack = playerRefs.attack;
        rangedAttack = playerRefs.rangedAttack;
        attackTrail = gameObject.GetComponentInChildren<TrailRenderer>();

        playerCombat = playerRefs.combat;
        controller = playerRefs.controller;
        rePlayer = playerRefs.rePlayer;

    }
	
	// Update is called once per frame
	void Update () {

        stats = playerRefs.stats;
        Debug.Log("The Player is" + rePlayer.descriptiveName);
        anim.SetFloat("Direction", rePlayer.GetAxis("MoveHorizontal"));
        anim.SetFloat("Speed", controller.velocity.sqrMagnitude);
        Debug.Log("The current state is " + currentAnimationClip);

		if(rePlayer.GetAxis("MoveVertical") > 0)
        {
            anim.SetBool("Forward", true);
            anim.SetBool("Backward", false);
            
        }

      

        if(rePlayer.GetAxis("MoveVertical") < 0)
        {
            anim.SetBool("Forward", false);
            anim.SetBool("Backward", true);
           
        }

        if(rePlayer.GetAxis("MoveVertical") < 1 & rePlayer.GetAxis("MoveVertical") > -1)
        {
            anim.SetBool("Forward", false);
            anim.SetBool("Backward", false);
            
        }

        if (rePlayer.GetAxis("MoveVertical") > 0 & rePlayer.GetAxis("MoveHorizontal") > 0)
        {
            anim.SetBool("Forward", true);
            anim.SetBool("Backward", false);

        }

        if (rePlayer.GetAxis("MoveVertical") > 0 & rePlayer.GetAxis("MoveHorizontal") < 0)
        {
            anim.SetBool("Forward", true);
            anim.SetBool("Backward", false);

        }

        if (rePlayer.GetAxis("MoveVertical") < 0 & rePlayer.GetAxis("MoveHorizontal") < 0)
        {
            anim.SetBool("Forward", false);
            anim.SetBool("Backward", true);

        }

        if (rePlayer.GetAxis("MoveVertical") < 0 & rePlayer.GetAxis("MoveHorizontal") > 0)
        {
            anim.SetBool("Forward", false);
            anim.SetBool("Backward", true);

        }

        if (rePlayer.GetAxis("MoveHorizontal") < 0)
        {
            anim.SetBool("Left", true);
            anim.SetBool("Right", false);
            
        }

        if (rePlayer.GetAxis("MoveHorizontal") > 0)
        {
            anim.SetBool("Left", false);
            anim.SetBool("Right", true);
            
        }

        if (rePlayer.GetAxis("MoveHorizontal") < 1 && rePlayer.GetAxis("MoveHorizontal") > -1)
        {
            anim.SetBool("Left", false);
            anim.SetBool("Right", false);
            
        }

        if (rePlayer.GetButton("Sprint") && rePlayer.GetAxis("MoveVertical") > 0 && stats.CurrentStamina > 0)
        {
            anim.SetBool("Sprinting", true); 
        }

        else
        {
            anim.SetBool("Sprinting", false);
        }

        if (!rePlayer.GetButton("Sprint") && rePlayer.GetAxis("MoveVertical") < 1)
        {
            anim.SetBool("Sprinting", false);
        }
        
        #region Attack Animations

        if (rePlayer.GetButtonDown("Attack") 
            && !anim.GetCurrentAnimatorStateInfo(0).IsName("Attack 1") 
            && !anim.GetCurrentAnimatorStateInfo(0).IsName("Attack 2") 
            && !anim.GetCurrentAnimatorStateInfo(0).IsName("Attack 3")
            && !anim.GetCurrentAnimatorStateInfo(0).IsName("Attack 4"))
        {
            if(attack != null)
            {
                attack.currentAttackNumber = 1;
            }

            else if (rangedAttack != null)
            {
                rangedAttack.currentAttackNumber = 1;
            }
            
            //anim.SetBool("Main Attack", true);
            anim.SetTrigger("Main Attack");
            
        }

        else if (rePlayer.GetButtonDown("Attack") && anim.GetCurrentAnimatorStateInfo(0).IsName("Attack 1"))
        {
            if (attack != null)
            {
                attack.currentAttackNumber = 2;
            }

            else if (rangedAttack != null)
            {
                rangedAttack.currentAttackNumber = 2;
            }
            //anim.SetBool("Main Attack 2", true);
            anim.SetTrigger("Main Attack 2");

        }

        else if (rePlayer.GetButtonDown("Attack") && anim.GetCurrentAnimatorStateInfo(0).IsName("Attack 2"))
        {
            if (attack != null)
            {
                attack.currentAttackNumber = 3;
            }

            else if (rangedAttack != null)
            {
                rangedAttack.currentAttackNumber = 3;
            }
            //anim.SetBool("Main Attack 3", true);
            anim.SetTrigger("Main Attack 3");

        }

        else if (rePlayer.GetButtonDown("Attack") && anim.GetCurrentAnimatorStateInfo(0).IsName("Attack 3"))
        {
            if (attack != null)
            {
                attack.currentAttackNumber = 4;
            }

            else if (rangedAttack != null)
            {
                rangedAttack.currentAttackNumber = 4;
            }
            //anim.SetBool("Main Attack 4", true);
            anim.SetTrigger("Main Attack 4");

        }

        /*else if (!rePlayer.GetButtonDown("Attack"))
        {
            anim.SetBool("Main Attack", false);
            anim.SetBool("Main Attack 2", false);
            anim.SetBool("Main Attack 3", false);
            anim.SetBool("Main Attack 4", false);
        }*/
        #endregion

        if (rePlayer.GetButton("Block") && !anim.GetCurrentAnimatorStateInfo(1).IsName("Block"))
        {
            anim.SetBool("Blocking", true);

        }

        else if (!rePlayer.GetButton("Block"))
        {
            anim.SetBool("Blocking", false);
            playerCombat.isBlocking = false;
        }

        if (rePlayer.GetButtonDown("LockOn") && anim.GetBool("LockedOn")== false)
        {
            anim.SetBool("LockedOn", true);

        }

        else if (rePlayer.GetButtonDown("LockOn") && anim.GetBool("LockedOn"))
        {
            anim.SetBool("LockedOn", false);
        }

        if (rePlayer.GetButtonDown("Dodge"))
        {
            anim.SetTrigger("Dodge");

        }
    }

    public override void AttackHit()
    {
        attack.Hit();
    }


    public override void AttackEnd()
    {
        attack.AEnd();
    }

    public void RangedAttackStandard()
    {
        rangedAttack.RangedAttackComboHandler(false);
    }

    public void RangedAttackFinal()
    {
        rangedAttack.RangedAttackComboHandler(true);
    }

    public void SetKnockStandard()
    {
        if (attack.knockForce != 1f)
        {
            attack.knockForce = 1f;
        }
    }

    public void SetKnockLastHit()
    {
        if (attack.knockForce != 30f)
        {
            attack.knockForce = 30f;
        }
    }

    public override void DodgeStart()
    {
        playerCombat.AvoidDamage();
    }

    public override void DodgeEnd()
    {
        playerCombat.StopDodge();
    }

    public override void DodgeMovement()
    {
        AnimatorClipInfo[] clipInfo = anim.GetCurrentAnimatorClipInfo(0);
        Debug.Log(clipInfo[0].clip.name);
        playerCombat.StartDodge();
    }





    /*Upublic void StreamBegin()
    {
        attackTrail.enabled = true; 

    }

    public void StreamEnd()
    {
        attackTrail.enabled = false;
    }*/
}
