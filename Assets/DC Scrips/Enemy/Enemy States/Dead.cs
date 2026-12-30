using UnityEngine;

public class Dead : IState
{
    [SerializeField] private EnemyRefs references;
    public Dead(EnemyRefs references)
    {
        this.references = references;
    }
    public Color GizmoColor()
    {
        return Color.black;
    }

    public void OnEnter()
    {
        references.anim.SetTrigger("Dead");
        references.movement.canMove = false;   
    }

    public void OnExit()
    {
        
    }

    public void Tick()
    {
        
    }

    
}
