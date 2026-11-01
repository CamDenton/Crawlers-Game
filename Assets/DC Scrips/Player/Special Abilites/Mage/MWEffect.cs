using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MWEffect : MonoBehaviour
{

    public string currentEffect;
    public float effectDuration;
    public float effectStrength;
    public int effectDamage;
    public AudioSource pushSound;

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        currentEffect = "Knockback";
    }

    void OnTriggerEnter(Collider coll)
    {

        if (coll.gameObject.tag == "Enemy")


        {
            if (!pushSound.isPlaying)
            {
                pushSound.Play();
            }

            Debug.Log("I have hit  " + coll);

            coll.GetComponent<StatusStates>().Knockback(effectStrength);

        }

        else
        {
            
        }
    }
}
