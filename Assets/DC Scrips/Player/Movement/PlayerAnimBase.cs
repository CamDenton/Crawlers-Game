using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PlayerAnimBase : MonoBehaviour {

    public abstract void AttackHit();


    public abstract void AttackEnd();

    public abstract void DodgeStart();

    public abstract void DodgeEnd();

    public abstract void DodgeMovement();

}
