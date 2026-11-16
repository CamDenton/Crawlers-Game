using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TemerHeal : MonoBehaviour
{
    public float hPower;
    public float radius;
    public float hDuration; 
    public LayerMask layer;


    // Use this for initialization
    void Start()
    {
        hPower = Random.Range(10, 20);
        hDuration = 1f; 
        radius = 30f;

        Invoke("startHealing", 1f);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void startHealing()
    {
        Collider[] targets = Physics.OverlapSphere(gameObject.transform.position, radius, layer, QueryTriggerInteraction.UseGlobal);

        foreach (Collider player in targets)
        {
            player.gameObject.GetComponent<StatusStates>().Heal(hDuration, hPower);

        }
    }
}
