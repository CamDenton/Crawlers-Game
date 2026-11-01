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
    void Burn(float duration, int power);
    IEnumerator Burning(float durationR, int powerR);
    
}

public interface IFreezeable
{
    void Freeze(float duration);
    IEnumerator Defrost(float durationR);
}

public interface IPoisonable
{
    void Poison(float duration, int power);
    IEnumerator Curing(float durationR, int powerR); 
}

public interface IPowerable
{
    void PowerUp(float duration, int power, string[] stats);
    IEnumerator PowerReturn(float durationR, string[] stats);
}

public interface IDebuffable
{
    void Debuff(float duration, int power, string[] stat);
    IEnumerator Rebuff(float durationR, string[] stats);
}

public interface IHealable
{
    void Heal(float duration, int power);
    IEnumerator Healing(float durationR, int powerR);

}
