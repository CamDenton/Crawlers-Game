using Rewired;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeAway : MonoBehaviour, Special {


    [SerializeField] PlayerReferences playerRefs;
    public float cost = 0;
    public float cooldown = 0;
    public bool cDActive = false;
    public float effectDuration;
    public PlayerStats stats;
    Vector3 playerV;
    public Animator anim;
    public GameObject playerObject;
    public GameObject effect;
    FadeAway fade;
    public bool isEnabled = false;
    Player rePlayer;

    public void Activate()
    {
        if (isEnabled)
        {

       
        Instantiate(effect, playerV, Quaternion.identity);
        stats.ChangeStamina(cost);
        playerRefs.status.Cloak(effectDuration);
        cDActive = true;
        anim.SetBool("Special", false);
        StartCoroutine(Ongoing(cooldown));

        }

    }

    public void Cancel()
    {
        playerRefs.status.isCloaked = false;
        cDActive = false;
    }

    public IEnumerator Ongoing(float cooldown)
    {
        if (rePlayer.GetButtonDown("Special"))
        {
            Cancel();
        }

        yield return new WaitForSeconds(cooldown);
        playerObject.tag = "Player";
        cDActive = false;
        Debug.Log("Cooldown is" + " " + cDActive);
        StopCoroutine(Ongoing(cooldown));
    }

    // Use this for initialization
    void Start () {
        playerRefs = GetComponent<PlayerReferences>();
        anim = playerRefs.anim;
        playerObject = gameObject;
        fade = GetComponent<FadeAway>();
        stats = playerRefs.stats;
        rePlayer = playerRefs.rePlayer;
        cooldown = effectDuration + 4;

    }
	
	// Update is called once per frame
	void Update () {
        
        playerV = transform.position;

        if (rePlayer.GetButtonDown("Special") && stats.CurrentStamina >= cost && cDActive == false && isEnabled)
        {
            anim.SetBool("Special", true);

        }

        else
        {

        }

        if(playerRefs.attack.hasHit)
        {
            Cancel();
        }
    }
}
