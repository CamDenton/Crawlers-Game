using UnityEngine;

public class Hit : IState
{
    [SerializeField] private EnemyRefs references;
    public Hit(EnemyRefs references)
    {
        this.references = references;
    }
    public Color GizmoColor()
    {
        return Color.orangeRed;
    }

    public void OnEnter()
    {
        /*if (!references.anim.GetCurrentAnimatorStateInfo(0).IsName("Hit"))
        {
            references.anim.SetTrigger("Hit");
        }

        else
        {
            return;
        }*/

        references.anim.SetTrigger("Hit");
    }

    public void OnExit()
    {
        
    }

    public void Tick()
    {
        if (references.stats.CurrentHealth <= 0)
        {
            references.combat.isDead = true;
        }
    }

   
}
