using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ImplodeEffect : MonoBehaviour {

    public float atkPower;
    public float knock;
    public float arwRadius;
    public float speed;
    public bool pull; 
    public float pullTime;
    public float pullSpeed;
    public float pullSpeedMod; 
    public Rigidbody projectileBody; 
    public Vector3 arwPosition;
    public Vector3 endLocation; 
    Vector3 movement; 
    public LayerMask layer;
    Collider[] targets;
    public GameObject effImplode;
    Renderer arrowRend;
    public GameObject arrowEff;
    public AudioSource implodeSound;
    public AudioSource explodeSound; 

	// Use this for initialization
	void Start () {
        speed = 20f;
        projectileBody = GetComponent<Rigidbody>();
        arwRadius = 50f;
        knock = 20f;
        pullSpeed = pullSpeedMod * Time.deltaTime;
        arrowRend = gameObject.GetComponent<Renderer>();
    }
	
	// Update is called once per frame
	void Update () {
        //movement = new Vector3(0, 0, 1 * speed) * Time.deltaTime;
        projectileBody.transform.position = Vector3.MoveTowards(projectileBody.transform.position, endLocation, speed * Time.deltaTime);
        //projectileBody.position += transform.TransformDirection(movement);
        arwPosition = projectileBody.position;

        if(pull)
        {
            foreach (Collider enemy in targets)
            {
                if (enemy.gameObject.tag == "Enemy")
                {
                    //enemy.gameObject.GetComponent<EnemyDamage>().Hit(atkPower);
                    enemy.gameObject.GetComponent<EnemyRefs>().agent.SetDestination(arwPosition); 
                }

                else
                {

                }

            }
        }

        else
        {

        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("I have collided.");
        speed = 0f;
        targets = Physics.OverlapSphere(arwPosition, arwRadius, layer, QueryTriggerInteraction.UseGlobal);

        if(!pull)
        {
            StartCoroutine(PullFunction());
        }
        
        

    }

    IEnumerator PullFunction()
    {
        pull = true; 
        Instantiate(effImplode, arwPosition, projectileBody.rotation);
        arrowRend.enabled = false;
        Destroy(arrowEff);
        implodeSound.Play();
        yield return new WaitForSeconds(pullTime);
        pull = false;
        gameObject.GetComponent<Collider>().enabled = false; 
        BlowAway();
    }

    private void BlowAway()
    {
        foreach (Collider enemy in targets)
        {
            enemy.gameObject.GetComponent<StatusStates>().Knockback(atkPower * 2);
            enemy.gameObject.GetComponent<EnemyCombat>().Hit(atkPower, knock);
            enemy.gameObject.GetComponent<EnemyRefs>().agent.ResetPath();
            explodeSound.Play();
        }

        StopCoroutine(PullFunction());
        Destroy(this.gameObject, 2);
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(arwPosition, 50f);
    }
}
