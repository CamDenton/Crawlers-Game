using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TemerPoison : MonoBehaviour
{
    public float duration;
    public float radius;
    public float power;
    public LayerMask layer;

    // Start is called before the first frame update
    void Start()
    {
        duration = Random.Range(4, 8);
        radius = 5f; 
        power = Random.Range(3, 6);

        InvokeRepeating("startBarb", 0, 1);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void startBarb()
    {
        Collider[] targets = Physics.OverlapSphere(gameObject.transform.position, radius, layer, QueryTriggerInteraction.UseGlobal);

        foreach (Collider enemy in targets)
        {
            enemy.gameObject.GetComponent<StatusStates>().Poison(duration, power);
            enemy.gameObject.GetComponent<StatusStates>().Stun(duration); 

        }
    }
}
