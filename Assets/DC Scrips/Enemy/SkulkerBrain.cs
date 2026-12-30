using UnityEngine;
using System;

public class SkulkerBrain : MonoBehaviour
{
    [SerializeField] private EnemyRefs references;
    [SerializeField] private StateMachine stateMachine;
    [SerializeField] private IState state;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        references = GetComponent<EnemyRefs>();
        stateMachine = new StateMachine();
        //STATES
        var FollowPlayer = new FollowPlayer(references);
        var Idle = new Idle(references);
        var Attacks = new Attacks(references);
        var Hit = new Hit(references);
        var Dead = new Dead(references);
        //TRANSITION
        At(Idle, FollowPlayer, () => references.movement.playerDetected);
        At(FollowPlayer, Idle, () => !references.movement.playerDetected);
        At(FollowPlayer, Attacks, () => references.movement.ClosetoPlayer());
        At(Attacks, FollowPlayer, () => !references.attack.canAttack);
        At(Hit, Idle, () => !references.combat.isHit);
        Any(Hit, () => references.combat.isHit);
        Any(Dead, () => references.combat.isDead);
        //START STATE
        stateMachine.SetState(Idle);
        //FUNCTIONS
        void At(IState from, IState to, Func<bool> condition) => stateMachine.AddTransition(from, to, condition);
        void Any(IState to, Func<bool> condition) => stateMachine.AddAnyTransition(to, condition);
    }

    // Update is called once per frame
    void Update()
    {
        state = stateMachine._currentState;
        stateMachine.Tick();
        Debug.Log("State is " + state.ToString());
    }

    private void OnDrawGizmos()
    {
        if(stateMachine != null)
        {
            Gizmos.color = stateMachine.GetGizmoColor();
            Gizmos.DrawSphere(transform.position + Vector3.up * 3, 0.4f);
        }
    }
}
