using Rewired;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreadTrail : MonoBehaviour, Special {

    [SerializeField] PlayerReferences playerRefs;
    public int cost = 50;
    public GameObject beaconObj; 
    GameObject newBeacon;
    public List<GameObject> beaconCount;
    public float cDown = 3;
    public bool cDActive = false;
    public bool isEnabled = false; 
    Vector3 parentPosition;
    public PlayerStats stats;
    public Animator anim;
    public GameObject instaPoint;
    int beaconLimit;
    Player rePlayer;

    public void Activate()
    {
        if (isEnabled == true)
        {

            if (beaconCount.Count < beaconLimit)
        {
            newBeacon = Instantiate(beaconObj, parentPosition, instaPoint.transform.rotation);
            anim.SetBool("Special 4", false);
            cDActive = true;
            StartCoroutine(Ongoing(cDown));
        }
      
        }
    }

    public void Cancel()
    {
        throw new System.NotImplementedException();
    }

    public IEnumerator Ongoing(float cooldown)
    {
        yield return new WaitForSeconds(cooldown);
        cDActive = false;
        Debug.Log("Cooldown is" + " " + cDActive);
        //Destroy(newProjectile);
        StopCoroutine(Ongoing(cooldown));
    }

    // Use this for initialization
    void Start () {
        beaconLimit = 3;
        playerRefs = GetComponent<PlayerReferences>();
        rePlayer = playerRefs.rePlayer;
        anim = playerRefs.anim;

    }
	
	// Update is called once per frame
	void Update () {
        parentPosition = instaPoint.transform.position;
        stats = playerRefs.stats;
        beaconCount = new List<GameObject>(GameObject.FindGameObjectsWithTag("beacon"));

        if (rePlayer.GetButtonDown("Special") && stats.CurrentStamina >= cost && cDActive == false && isEnabled && beaconCount.Count < beaconLimit)
        {
            anim.SetBool("Special 4", true);
            //Activate();
        }
    }
}
