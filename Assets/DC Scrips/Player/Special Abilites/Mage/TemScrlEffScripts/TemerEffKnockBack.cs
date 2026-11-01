using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TemerEffKnockBack : MonoBehaviour {

    public float strength;
    public float radius;
    public LayerMask layer; 


    // Use this for initialization
    void Start () {
        strength = Random.Range(10, 20);
        radius = 30f;

        Invoke("startKnockback", 3);
    }
	
	// Update is called once per frame
	void Update () {
		
	}

    public void startKnockback()
    {
        Collider[] targets = Physics.OverlapSphere(gameObject.transform.position, radius, layer, QueryTriggerInteraction.UseGlobal);

        foreach (Collider enemy in targets)
        {
            enemy.gameObject.GetComponent<StatusStates>().Knockback(strength);

        }
    }
}
