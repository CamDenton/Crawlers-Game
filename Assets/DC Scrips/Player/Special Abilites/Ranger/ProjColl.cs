using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjColl : MonoBehaviour {

    public GameObject homingParent;
    public HomingArrow homeScr; 
    public float attNum; 

	// Use this for initialization
	void Start () {
        homeScr = homingParent.GetComponent<HomingArrow>(); 
	}
	
	// Update is called once per frame
	void Update () {
        attNum = homeScr.damage;
	}

    private void OnTriggerEnter(Collider coll)
    {
        if (coll.gameObject.tag == "Enemy")
        {
            coll.gameObject.GetComponent<EnemyCombat>().Hit(attNum, 30f);
            Destroy(homingParent);
        }

        else
        {
            
        }

    }
}
