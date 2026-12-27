using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class Classes : ScriptableObject {
    public string playerName = string.Empty;
    public string className;
    public float currentHealth = 0;
    public float maxHealth = 0;
    public float armor = 0;
    public float currentStamina = 0;
    public float maxStamina = 0;
    public float currentMana = 0;
    public float maxMana = 0;
    public float attack = 0;
    public float intelligence = 0;
    public float weight = 0;
    public float speed = 0;
    public float numberOfAttacks;


    public string PlayerName
    {
        get { return playerName; }
        set { playerName = value; }
    }

    public string ClassName
    {
        get { return className ; }

    }

    public float CurrentHealth
    {
        get { return currentHealth; }
        set { currentHealth = value; }
    }

    public float MaxHealth
    {
        get { return maxHealth; }
        set { maxHealth = value; }
    }

    public float Armor
    {
        get { return armor; }
        set { armor = 0; }
    }

    public float CurrentStamina
    {
        get { return currentStamina; }
        set { currentStamina = value; }
    }

    public float MaxStamina
    {
        get { return maxStamina; }
        set { maxStamina = value; }
    }

    public float CurrentMana
    {
        get { return currentMana; }
        set { currentMana = value; }
    }

    public float MaxMana
    {
        get { return maxMana; }
        set { maxMana = value; }
    }

    public float Attack
    {
        get { return attack; }
        set { attack = value; }
    }

    public float Intelligence
    {
        get { return intelligence; }
        set { intelligence = value; }
    }

    public float Weight
    {
        get { return weight; }
        set { weight = value; }
    }

    public float Speed
    {
        get { return speed; }
        set { speed = value; }
    }

    public float NumberOfAttacks
    {
        get { return numberOfAttacks; }
        set { numberOfAttacks = value; }
    }


}
