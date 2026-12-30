using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TemerVulnEff : MonoBehaviour
{
    public float duration;
    public float distance;
    public float damage; 
    public GameObject castPoint;
    public Vector3 castPointV; 
    public LayerMask layer;


    // Use this for initialization
    void Start()
    {
        duration = Random.Range(3, 8);
        damage = Random.Range(10, 20);
        distance = 30f;

        Invoke("startVuln", 3);
    }

    // Update is called once per frame
    void Update()
    {
        castPointV = castPoint.transform.position; 
    }

    public void startVuln()
    {
        RaycastHit[] hits;
        hits = Physics.RaycastAll(castPointV, castPoint.transform.forward, distance, layer, QueryTriggerInteraction.UseGlobal);

        foreach (RaycastHit enemy in hits)
        {
            enemy.collider.gameObject.GetComponent<StatusStates>().Exposed(duration);
            enemy.collider.gameObject.GetComponent<EnemyCombat>().Hit(damage, 0);

        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(castPointV, castPoint.transform.TransformDirection(Vector3.forward) * 1000);
    }
}
