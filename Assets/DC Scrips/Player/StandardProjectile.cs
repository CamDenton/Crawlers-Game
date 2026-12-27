using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StandardProjectile : MonoBehaviour {

    public string parentName = string.Empty;
    //public GameObject parentObj;
    public float damage;
    public float currentDamage;
    Rigidbody projectileBody;
    public Vector3 endLocation; 
    public float velocity;
    public float speed;
    public string currentEffect = null;
    public float effectDuration;
    public float effectStrength;
    public float effectDamage;
    public float knock;

    private void Awake()
    {
        projectileBody = GetComponentInChildren<Rigidbody>();
        velocity = 75f;
        //projectileBody.AddRelativeForce(transform.TransformDirection(Vector3.forward) * velocity, ForceMode.Impulse);
    }

    // Use this for initialization
    void Start()
    {
        
        
        currentDamage = damage;
        
    }

    // Update is called once per frame
    void Update()
    {
        //projectileBody.AddRelativeForce(transform.TransformDirection(Vector3.forward) * velocity, ForceMode.Acceleration);
        //projectileBody.GetComponentInChildren<Rigidbody>().velocity = projectileBody.transform.forward * velocity;
        projectileBody.transform.position = Vector3.MoveTowards(projectileBody.transform.position, endLocation, velocity * Time.deltaTime);
        Debug.Log(damage + " The Spell's Damage");

    }

    void OnTriggerEnter(Collider coll)
    {
        Debug.Log("Object Hit is " + coll.name);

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
