using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class HomingArrow : MonoBehaviour {


    public NavMeshAgent arrowNav;
    Rigidbody projectileBody;
    public float velocity = 30;
    public float damage = 0;
    public bool targeting;
    public GameObject target;
    public GameObject collObj;


    // Use this for initialization
    void Start()
    {
        arrowNav = gameObject.GetComponent<NavMeshAgent>();
        projectileBody = gameObject.GetComponent<Rigidbody>();
        //projectileBody.AddRelativeForce(transform.TransformDirection(Vector3.forward) * velocity, ForceMode.Impulse);
    }

    // Update is called once per frame
    void Update()
    {
        /*
        transform.rotation = Quaternion.LookRotation(arrowNav.velocity.normalized);
        /*if(!targeting)
        {
            arrowNav.Move((Vector3.forward * 15) * Time.deltaTime);
        }
       */

        /*if (targeting)
        {
            Home(target);
        }

        else
        {
            //Move();
        }
        */
        
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Enemy")
        {
            target = other.gameObject;
            targeting = true;
        }


    }


    /*public void Home(GameObject targetObj)
    {
        gameObject.transform.LookAt(target.transform);
        arrowNav.destination = target.transform.position;
    }

    public void Move()
    {
        arrowNav.updateRotation = false;
        arrowNav.Move(Vector3.forward);
    }
    */
    
}
