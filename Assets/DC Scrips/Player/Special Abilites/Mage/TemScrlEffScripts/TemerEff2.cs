using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TemerEff2 : MonoBehaviour {

    public float duration;
    public float radius;
    public LayerMask layer; 

	// Use this for initialization
	void Start () {

        duration = Random.Range(4, 8);
        radius = 5;

        InvokeRepeating("startStun", 0, 1);
	}
	
	// Update is called once per frame
	void Update () {
		
	}

    public void startStun()
    {
        Collider[] targets = Physics.OverlapSphere(gameObject.transform.position, radius, layer, QueryTriggerInteraction.UseGlobal);

        foreach (Collider enemy in targets)
        {
            enemy.gameObject.GetComponent<StatusStates>().Stun(duration);

        }
    }

    /*private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(gameObject.transform.position, radius);
    }*/
}
