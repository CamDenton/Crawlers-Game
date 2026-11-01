using UnityEngine;
using UnityEngine.AI;

public class PointClickCombat : MonoBehaviour
{
    public NavMeshAgent agent;
    public LayerMask worldLayer;
    LayerMask enemyLayer;
    public Vector3 mousePoint;
    public Vector3 startPoint;
    public float maxRange; 

    // Use this for initialization
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        worldLayer = LayerMask.GetMask("World");
        enemyLayer = LayerMask.GetMask("Enemy");
        startPoint = gameObject.transform.position;

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            StartMove();

        }

    }

    public void StartMove()
    {
        RaycastHit hit;
        
        if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out hit, worldLayer))
        {
            agent.destination = hit.point;
            Debug.Log("Hit target it" + hit.collider.gameObject.name);
            //mousePoint = Input.mousePosition;

        }

        else if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out hit, enemyLayer))
        {
            agent.destination = hit.point;

            agent.stoppingDistance = 5;
            Debug.Log("Hit target it" + hit);
            mousePoint = Input.mousePosition;
        }

        else
        {
            Debug.Log("Hit target was nothing.");
            mousePoint = Input.mousePosition;
            Debug.DrawRay(Camera.main.ScreenPointToRay(Input.mousePosition).origin, hit.point, Color.red, 30f);
            agent.destination = hit.point;
        }
    }
}
