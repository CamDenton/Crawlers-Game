using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PSProjectile : MonoBehaviour {

    public string parentName = string.Empty;
    public float damage;
    [SerializeField] float knock;
    public float currentDamage;
    public string currentEffect;
    public float effectDuration;
    public float effectStrength;
    public float effectDamage;
    Rigidbody projectileBody;
    public float velocity;
    public Vector3 endLocation; 
    public AudioSource shotSound;

    // Use this for initialization
    void Start () {

        velocity = 75;
        knock = 30f;
        projectileBody = GetComponent<Rigidbody>();
        currentDamage = damage;
        //projectileBody.AddRelativeForce(transform.TransformDirection(Vector3.forward) * velocity, ForceMode.Impulse);
    }
	
	// Update is called once per frame
	void Update () {
        projectileBody.transform.position = Vector3.MoveTowards(projectileBody.transform.position, endLocation, velocity * Time.deltaTime);
    }

    void OnTriggerEnter(Collider coll)
    {

        if (coll.gameObject.tag == "Enemy")


        {
            coll.gameObject.GetComponent<EnemyCombat>().Hit(currentDamage, knock);
            Debug.Log("I have hit  " + coll);

            switch (currentEffect)
            {
                case "Stun":
                    coll.GetComponent<StatusStates>().Stun(effectDuration);
                    break;

                case "Knockback":
                    coll.GetComponent<StatusStates>().Knockback(effectStrength);
                    break;

                case "Burn":
                    coll.GetComponent<StatusStates>().Burn(effectDuration, effectDamage);
                    break;

                case "Poison":
                    coll.GetComponent<StatusStates>().Poison(effectDuration, effectDamage);
                    break;
            }


        }

        else
        {

        }

        Debug.Log("Trigger Hit with damage " + currentDamage);
        Destroy(gameObject);



    }
}
