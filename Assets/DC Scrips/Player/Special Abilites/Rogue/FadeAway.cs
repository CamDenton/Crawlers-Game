using Rewired;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeAway : MonoBehaviour, Special {


    private string specialButton = string.Empty;
    [SerializeField] PlayerReferences playerRefs;
    public float cost = 0;
    public float cooldown = 0;
    public bool cDActive = false;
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
        if (fade.enabled == true)
        {

       
        Instantiate(effect, playerV, Quaternion.identity);
        stats.ChangeStamina(cost);
        playerObject.tag = "Untagged";
        cDActive = true;
        anim.SetBool("Special", false);
        StartCoroutine(Ongoing(cooldown));

        }

    }

    public void Cancel()
    {
        playerObject.tag = "Player";
        cDActive = false;
    }

    public IEnumerator Ongoing(float cooldown)
    {
        if (Input.GetButtonDown(specialButton))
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
    }
}
