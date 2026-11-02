using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TemerBurnEff : MonoBehaviour
{
    public float duration;
    public float radius;
    public int power; 
    public LayerMask layer;

    // Use this for initialization
    void Start()
    {

        duration = Random.Range(4, 8);
        radius = 5f;
        power = 1; 

        InvokeRepeating("startBurn", 0, 3);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void startBurn()
    {
        Collider[] targets = Physics.OverlapSphere(gameObject.transform.position, radius, layer, QueryTriggerInteraction.UseGlobal);

        foreach (Collider enemy in targets)
        {
            enemy.gameObject.GetComponent<StatusStates>().Burn(duration, power);

        }
    }

    private void OnDestroy()
    {
        CancelInvoke();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.orange;
        Gizmos.DrawSphere(gameObject.transform.position, 5f);
    }
}
