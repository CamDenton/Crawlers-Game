using UnityEngine;

public class Attacks : IState
{
    [SerializeField] private EnemyRefs references;
    public Attacks(EnemyRefs references)
    {
        this.references = references;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnEnter()
    {
        if (!references.anim.GetCurrentAnimatorStateInfo(0).IsName("Attack 1"))
        {
            references.anim.SetTrigger("Attack 1");
        }

        else
        {
            return;
        }

    }

    public void OnExit()
    {
        //references.anim.SetBool("Attack 1", false);
    }

    public void Tick()
    {
        if (!references.movement.ClosetoPlayer())
        {
            references.attack.canAttack = false;
        }
    }

    public Color GizmoColor()
    {
        return Color.red;
    }
}
