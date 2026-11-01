using UnityEngine;

public class FollowPlayer : IState
{
    [SerializeField] private EnemyRefs references;
    public FollowPlayer(EnemyRefs references)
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
        references.movement.Approach();
    }

    public void OnExit()
    {
        references.movement.Rest();
    }

    public void Tick()
    {
        references.movement.UpdateSpeed();
    }

    public Color GizmoColor()
    {
        return Color.blue;
    }
}
