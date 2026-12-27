using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VSProjectile : MonoBehaviour {

    public string parentName = string.Empty;
    public float damage;
    [SerializeField] float knock;
    public float currentDamage;
    public float vDura; 
    Rigidbody projectileBody;
    public float velocity;
    public AudioSource shotSound;

    public GameObject parentPlayer;
    
    // Use this for initialization
    void Start () {
        velocity = 75;
        knock = 20f;
        projectileBody = GetComponent<Rigidbody>();
        currentDamage = damage;
        //projectileBody.AddRelativeForce(transform.TransformDirection(Vector3.forward) * velocity, ForceMode.Impulse);
    }
	
	// Update is called once per frame
	void Update () {
        projectileBody.GetComponentInChildren<Rigidbody>().linearVelocity = projectileBody.transform.forward * velocity;
    }

    void OnTriggerEnter(Collider coll)
    {

        if (coll.gameObject.tag == "Enemy")


        {
            coll.gameObject.GetComponent<EnemyCombat>().Hit(currentDamage, knock);
            coll.gameObject.GetComponent<StatusStates>().Exposed(vDura);
            parentPlayer.GetComponent<VitalShot>().eName = coll.GetComponent<EnemyRefs>().stats.eName;
            parentPlayer.GetComponent<VitalShot>().eATT = coll.GetComponent<EnemyRefs>().stats.Attack.ToString();
            parentPlayer.GetComponent<VitalShot>().eInt = coll.GetComponent<EnemyRefs>().stats.Intelligence.ToString();
            parentPlayer.GetComponent<VitalShot>().eArm = coll.GetComponent<EnemyRefs>().stats.Armor.ToString();
            parentPlayer.GetComponent<VitalShot>().eWT = coll.GetComponent<EnemyRefs>().stats.Weight.ToString();
            

            parentPlayer.GetComponent<VitalShot>().stunStat = coll.GetComponent<EnemyRefs>().status.stunnable;
            parentPlayer.GetComponent<VitalShot>().burnStat = coll.GetComponent<EnemyRefs>().status.flammable;
            parentPlayer.GetComponent<VitalShot>().poisonStat = coll.GetComponent<EnemyRefs>().status.poisonable;
            parentPlayer.GetComponent<VitalShot>().buffBat = coll.GetComponent<EnemyRefs>().status.buffable;
            parentPlayer.GetComponent<VitalShot>().vulStat = coll.GetComponent<EnemyRefs>().status.exposeable; 
            parentPlayer.GetComponent<VitalShot>().ShowMenu();

            Debug.Log("I have hit  " + coll);

        }

        else
        {

        }

        Debug.Log("Trigger Hit with damage " + currentDamage);
        Destroy(gameObject);



    }
}
