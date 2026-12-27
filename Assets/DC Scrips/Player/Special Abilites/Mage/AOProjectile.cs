using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AOProjectile : MonoBehaviour {

    public float damage;
    [SerializeField] float knock; 
    public float currentDamage;
    public float timedDmg; 
    public string currentEffect;
    public float effectDuration;
    public float effectStrength;
    public float effectDamage;
    Rigidbody projectileBody;
    public float velocity;
    public Vector3 endLocation;
    public AudioSource shotSound;

    // Use this for initialization
    void Start()
    {

        velocity = 25;
        knock = 20f;
        projectileBody = GetComponent<Rigidbody>();
        currentDamage = damage + timedDmg;
        StartCoroutine(IncrementPower());
    }

    // Update is called once per frame
    void Update()
    {
        projectileBody.transform.position = Vector3.MoveTowards(projectileBody.transform.position, endLocation, velocity * Time.deltaTime);
        this.gameObject.transform.localScale += new Vector3(0.05f, 0.05f, 0.05f); 
    }

    public IEnumerator IncrementPower()
    {
        for (int i = 0; i <= 20; i++)
        {
            timedDmg+= 2;
            //this.gameObject.transform.localScale += this.gameObject.transform.localScale;
            yield return new WaitForSeconds(1);
        }
    }

    void OnTriggerEnter(Collider coll)
    {

        if (coll.gameObject.tag == "Enemy")


        {
            if(!shotSound.isPlaying)
            {
                shotSound.Play();
            }
            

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
            if (!shotSound.isPlaying)
            {
                shotSound.Play();
            }
        }

        Debug.Log("Trigger Hit with damage " + currentDamage);
        StopCoroutine(IncrementPower());
        Destroy(gameObject, 3);



    }
}
