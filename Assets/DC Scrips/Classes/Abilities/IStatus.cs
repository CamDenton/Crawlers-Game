using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public interface IStunnable
{
    void Stun(float duration);
    IEnumerator StunReturn(float durationR);

}

public interface IKnockable
{
    void Knockback(float strength);
}

public interface IExplosive
{
    void Explode(float strength);
}

public interface ICloakable
{
    void Cloak(float duration);
    IEnumerator Visible(float durationV); 
}

public interface IBurnable
{
    void Burn(float duration, float power);
    void BurnContinuous(float power);
    IEnumerator Burning(float durationR, float powerR);
    
}

public interface IFreezeable
{
    void Freeze(float duration);
    IEnumerator Unfreeze(float durationR);
}

public interface IPoisonable
{
    void Poison(float duration, float power);
    void PoisonContinuous(float power);
    IEnumerator Curing(float durationR, float powerR); 
}

public interface IPowerable
{
    void PowerUp(float duration, float power, string[] stats);
    void PowerUpContinuous(float power, string[] stats);
    IEnumerator PowerReturn(float durationR, float dePower, string[] stats);
}

public interface IDebuffable
{
    void Debuff(float duration, float power, string[] stats);
    void DeBuffContinuous(float power, string[] stats);
    IEnumerator Rebuff(float durationR, float repower, string[] stats);
}

public interface IHealable
{
    void Heal(float duration, float power);
    IEnumerator Healing(float durationR, float powerR);

}
