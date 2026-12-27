using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerCombat : MonoBehaviour {
    [SerializeField] PlayerReferences playerRefs; 
    playerAnim pAnims;
    public Animator anim;
    PlayerMov playerMovement;
    PlayerStats playerStats;
    CharacterController controller;
    public Slider healthBar;
    public Slider staminaBar;
    public Slider manaBar; 
    public Image damagedImage;
    public bool isDead;
    public bool isBlocking;
    public bool isDodging;
    [SerializeField] private Vector3 knockBackVelocity = Vector3.forward * 5;
    [SerializeField] private Vector3 dodgeForwardVelocity = Vector3.forward * 5;
    [SerializeField] private Vector3 dodgeSideVelocity = Vector3.right * 5;
    [SerializeField] private float friction = 5f;
    [SerializeField] private float knockForce = 30f;
    [SerializeField] private float dodgeForce = 20f;
    [SerializeField] private Vector3 trackForward;
    [SerializeField] private Vector3 backDir;
    [SerializeField] private Vector3 trackRight;
    [SerializeField] private Vector3 rightDir;




    // Use this for initialization
    void Start () {
        playerRefs = GetComponent<PlayerReferences>();
        anim = playerRefs.anim;
        controller = playerRefs.controller;
        playerMovement = playerRefs.movement;
        playerStats = playerRefs.stats;
        playerStats.CurrentHealth = playerStats.MaxHealth;
        pAnims = playerRefs.pAnim;


    }
	
	// Update is called once per frame
	void Update () {
        healthBar.value = playerStats.CurrentHealth;
        staminaBar.value = playerStats.CurrentStamina;
        if(playerRefs.stats.usesInt)
        {
            manaBar.value = playerStats.CurrentMana;
        }

        if(isDead == true)
        {
            Death();
        }

        if (knockBackVelocity.magnitude > 0.05f)
        {
            controller.Move(knockBackVelocity * Time.deltaTime);
            knockBackVelocity = Vector3.Lerp(knockBackVelocity, Vector3.zero, friction * Time.deltaTime);
            playerMovement.currentSpeed = 0;
        }

        else
        {
            knockBackVelocity = Vector3.zero;
            //playerMovement.currentSpeed = playerMovement.speed;
        }

        if (dodgeForwardVelocity.magnitude > 0.05f)
        {
            controller.Move(dodgeForwardVelocity * Time.deltaTime);
            dodgeForwardVelocity = Vector3.Lerp(dodgeForwardVelocity, Vector3.zero, friction * Time.deltaTime);
            
        }

        else
        {
            dodgeForwardVelocity = Vector3.zero;
            
        }

        if (dodgeSideVelocity.magnitude > 0.05f)
        {
            controller.Move(dodgeSideVelocity * Time.deltaTime);
            dodgeSideVelocity = Vector3.Lerp(dodgeSideVelocity, Vector3.zero, friction * Time.deltaTime);

        }

        else
        {
            dodgeSideVelocity = Vector3.zero;

        }


    }

   

    public void Hit(float damage)
    {
        if (isBlocking && !isDodging)
        {
            anim.SetTrigger("BlockHit");
            playerStats.CurrentHealth = playerStats.CurrentHealth - damage/2;
            trackForward = transform.forward;
            trackForward.y = 0f;
            backDir = -trackForward.normalized;
            knockBackVelocity = backDir * (knockForce / 2);
        }

        else if (!isDodging)
        {
            {
                playerStats.CurrentHealth = playerStats.CurrentHealth - damage;

                if (!anim.GetCurrentAnimatorStateInfo(0).IsName("Hit"))
                {
                    anim.Play("Hit");
                    trackForward = transform.forward;
                    trackForward.y = 0f;
                    backDir = -trackForward.normalized;
                    knockBackVelocity = backDir * knockForce;

                }
            }
        }
        

        if (playerStats.CurrentHealth <= 0)
        {
            Death();
  
        }

        else
        {
            return;
        }

    }

    public void Blocking()
    {
        isBlocking = true;
    }

    public void NotBlocking()
    {
        isBlocking = false;
    }

    /*public void BlockHitEnd()
    {
        anim.SetTrigger("BlockHit");
    }*/

    void Death()
    {
        isDead = true; 
        playerMovement.enabled = false;
        anim.SetBool("Dead", true);
        anim.Play("Death");
        pAnims.enabled = false;
        
    }

    void Respawn()
    {
        isDead = false;
        playerStats.CurrentHealth = playerStats.MaxHealth / 4;
        playerMovement.enabled = true;
        anim.SetBool("Dead", false);
        pAnims.enabled = true;
    }

    public void StartDodge()
    {
        Debug.Log("Start Dodge worked");
        Debug.Log(anim.GetCurrentAnimatorStateInfo(0).IsName("Roll"));

        if (anim.GetCurrentAnimatorStateInfo(0).IsName("Strafe Movement.Dodge Left"))
        {
            trackRight = transform.right;
            trackRight.y = 0f;
            rightDir = -trackRight.normalized;
            dodgeSideVelocity = rightDir * dodgeForce;
        }

        else if (anim.GetCurrentAnimatorStateInfo(0).IsName("Strafe Movement.Dodge Right"))
        {
            trackRight = transform.right;
            trackRight.y = 0f;
            rightDir = trackRight.normalized;
            dodgeSideVelocity = rightDir * dodgeForce;
        }

        else if (anim.GetCurrentAnimatorStateInfo(0).IsName("Strafe Movement.Roll Forward") ||
           anim.GetCurrentAnimatorStateInfo(0).IsName("Roll"))
        {
            Debug.Log("Roll worked");
            trackForward = transform.forward;
            trackForward.y = 0f;
            backDir = trackForward.normalized;
            dodgeForwardVelocity = backDir * dodgeForce;
        }

        else if (anim.GetCurrentAnimatorStateInfo(0).IsName("Strafe Movement.Roll Backward"))
        {
            if (anim.GetBool("Backward"))
            {
                trackForward = transform.forward;
                trackForward.y = 0f;
                backDir = trackForward.normalized;
                dodgeForwardVelocity = backDir * dodgeForce;
            }

            else
            {
                trackForward = transform.forward;
                trackForward.y = 0f;
                backDir = -trackForward.normalized;
                dodgeForwardVelocity = backDir * dodgeForce;
            }
            
        }

        else
        {
            Debug.Log("Nothing Worked");
        }

    }

    public void AvoidDamage()
    {
        isDodging = true; 
    }

    public void StopDodge()
    {
        isDodging = false; 
    }

    void Interact()
    {
        if(isDead == true)
        {
            Respawn();
        }
    }
}
