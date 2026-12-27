using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MBProjectile : MonoBehaviour {

    public MirageBomb mirageParent; 
    public string parentName = string.Empty;
    public float damage;
    public float currentDamage;
    public float bombRadius;
    public string currentEffect;
    public float effectDuration;
    public float effectStrength;
    public float effectDamage;
    [SerializeField] float knock;
    [SerializeField] float forwardForce;
    [SerializeField] float upForce;
    Rigidbody projectileBody;
    public float speed;
    public float speedV;
    float explosionTime;
    [SerializeField] Vector3 movement;
    [SerializeField] Vector3 fwdMovement;
    [SerializeField] Vector3 upMovement;
    public Transform bombT;
    public GameObject explosion;
    GameObject explClone;
    public Vector3 bombV;
    public LayerMask layer; 
    Renderer bombRend;
    SphereCollider bombColl;
    public AudioSource bombSound; 

    // Use this for initialization
    void Start () {

        speed = 15f;
        speedV = 10f;
        knock = 40f;
        forwardForce = 15f;
        upForce = 10f;
        fwdMovement = transform.forward * forwardForce;
        upMovement = Vector3.up * upForce;
        projectileBody = GetComponent<Rigidbody>();
        movement = fwdMovement + upMovement;
        projectileBody.linearVelocity = movement;
        currentDamage = damage;
        bombRadius = 8f;
        explosionTime = 3;
        bombRend = gameObject.GetComponent<Renderer>();
        bombColl = gameObject.GetComponent<SphereCollider>();
        bombSound = GetComponent<AudioSource>();
    }
	
	// Update is called once per frame
	void Update () {
        
        bombV = projectileBody.position;
        bombT = gameObject.transform;

        

    }

    void OnCollisionEnter(Collision collision)
    {
        explClone = Instantiate(explosion, bombV, bombT.rotation);
        bombRend.enabled = false;
        speed = 0;
        speedV = 0;
        bombColl.enabled = false;
        bombSound.Play();

        Collider[] targets = Physics.OverlapSphere(bombV, bombRadius, layer, QueryTriggerInteraction.UseGlobal);

        foreach (Collider enemy in targets)
        {
            if (enemy.gameObject.tag == "Enemy")
            {
                enemy.GetComponent<EnemyCombat>().Hit(currentDamage, knock);

                switch (currentEffect)
                {
                    case "Stun":
                        enemy.GetComponent<StatusStates>().Stun(effectDuration);
                        break;

                    case "Knockback":
                        enemy.GetComponent<StatusStates>().Knockback(effectStrength);
                        break;

                    case "Burn":
                        enemy.GetComponent<StatusStates>().Burn(effectDuration, effectDamage);
                        break;

                    case "Poison":
                        enemy.GetComponent<StatusStates>().Poison(effectDuration, effectDamage);
                        break;
                }
            }

            else
            {

            }
        }

        StartCoroutine(DestroyObject());
    }

    IEnumerator DestroyObject()
    {
        yield return new WaitForSeconds(1f);
        Destroy(explClone);
        Destroy(gameObject); 
    }


}
