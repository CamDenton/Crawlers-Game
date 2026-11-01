using UnityEngine;

public class Idle : IState
{
    [SerializeField] private EnemyRefs references;
    public Idle(EnemyRefs references)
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
        if (!references.agent.isStopped)
        {
            references.agent.isStopped = true;
        }

        else
        {
            return;
        }
        
    }

    public void OnExit()
    {
        return;
    }

    public void Tick()
    {
        if (!references.agent.isStopped)
        {
            references.agent.isStopped = true;
        }

        else
        {
            return;
        }
    }

    public Color GizmoColor()
    {
        return Color.gray;
    }
}
