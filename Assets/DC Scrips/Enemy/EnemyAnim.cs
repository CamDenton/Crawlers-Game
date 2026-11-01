using UnityEngine;
using UnityEngine.AI;

public class EnemyAnim : MonoBehaviour
{
    [SerializeField] private Animator anim;
    [SerializeField] private EnemyMovement movement;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private CharacterController controller;
    [SerializeField] private Vector3 direction;
    [SerializeField] private EnemyRefs reference;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        reference = gameObject.GetComponent<EnemyRefs>();
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        direction = gameObject.transform.position;
        reference.anim.SetFloat("Speed", reference.agent.velocity.sqrMagnitude);
        reference.anim.SetFloat("Direction", reference.agent.velocity.x);
    }

    public void EnemyAttackHit()
    {
        reference.attack.Hit();
    }

    public void EnemyAttackEnd()
    {
        reference.attack.AEnd();
    }
}
