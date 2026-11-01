using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Rewired; 

public class ExplosiveRoar : MonoBehaviour, Special
{
    private string specialButton = string.Empty;
    string currentEffect;
    public float effectDuration;
    float effectStrength; 
    public float roarRadius = 0;
    public float strength = 0;
    public int cost = 0;
    public float cooldown = 0;
    public bool cDActive = false;
    Vector3 playerV;
    Vector3 playerV_2;
    Vector3 direction;
    PlayerAttack weapon;
    CharacterController playerController;
    public LayerMask layer;
    public GameObject currentHit;
    public PlayerStats stats;
    public Animator anim;
    public GameObject effect;
    public bool isEnabled = false;

    public int playerID;
    public GameObject pidArray;
    public Player rePlayer;
    public PlayerIdArrays ids;
    public Vector3 moveVector;


    public void Activate()
    {
        Debug.Log("Activate has happened");
        Instantiate(effect, playerV_2, Quaternion.identity);
        Collider[] targets = Physics.OverlapSphere(playerV, roarRadius, layer, QueryTriggerInteraction.UseGlobal);
        stats.ChangeStamina(cost);
        GameObject targetsObj; 

        if (targets.Length > 0)
        {

            foreach (Collider enemy in targets)
            {
                targetsObj = enemy.gameObject;
                Debug.Log(enemy.gameObject.name);
                targetsObj.GetComponent<StatusStates>().Knockback(strength);

                switch (currentEffect)
                {
                    case "Stun":
                        enemy.gameObject.GetComponent<StatusStates>().Stun(effectDuration);
                        break;

                    case "Burn":
                        enemy.gameObject.BroadcastMessage("Burn", effectDuration, SendMessageOptions.DontRequireReceiver);
                        break;
                    
                    default:
                        break;
                }
            }
        }

        else
        {
            return;
        }
            cDActive = true;
            anim.SetBool("Special", false);
            StartCoroutine(Ongoing(cooldown));


    }

    public void Cancel()
    {
       
    }

    public IEnumerator Ongoing(float cooldown)
    {
        yield return new WaitForSeconds(cooldown);
        cDActive = false;
        Debug.Log("Cooldown is" + " " + cDActive);
        StopCoroutine(Ongoing(cooldown));
    }

    void Start()
    {
        playerController = gameObject.GetComponent<CharacterController>();
        playerV = transform.position + playerController.center;
        anim = GetComponent<Animator>();
        weapon = gameObject.GetComponentInChildren<PlayerAttack>();

        pidArray = GameObject.Find("PlayerIdArray");
        ids = pidArray.GetComponent<PlayerIdArrays>();
        playerID = ids.playerIDs[0];
        rePlayer = ReInput.players.GetPlayer(playerID);

    }

    void Update()
    {
        playerV = transform.position + playerController.center;
        playerV_2 = transform.position; 
        direction = transform.forward;
        stats = gameObject.GetComponent<PlayerStats>();
        currentEffect = weapon.currentEffect;
        effectDuration = weapon.effectDuration;
        effectStrength = weapon.effectStrength;
        strength = stats.playerFinalDmg * 2;

        if (rePlayer.GetButton("Special") && stats.CurrentStamina >= cost && cDActive == false && isEnabled == true)
        {
            anim.SetBool("Special", true);
            
        }

        else
        {

        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(playerV, roarRadius);
    }

}
