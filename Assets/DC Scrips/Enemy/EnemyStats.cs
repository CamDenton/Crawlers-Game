using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStats : MonoBehaviour {
    public EnemyType type;
    public string eName;
    protected float eCurrentHealth;
    protected float eMaxhealth; 
    protected float eCurrentStamina;
    protected float eMaxStamina;
    protected float eCurrentMana;
    protected float eMaxMana; 
    public float eAttack;
    public float finalAttack;
    protected float eArmor;
    protected float eIntelligence;
    protected float eWeight;
    protected float eSpeed;
    float atkbuffMod = 0;
    float intBuffMod = 0;
    float armBuffMod = 0;
    float atkDebuffMod = 0;
    float intDebuffMod = 0;
    float armDeBuffMod = 0;
    float speedBuffMod = 0;
    float speedDebuffMod = 0;
    public bool usesAtk;
    public bool usesInt;

    // Use this for initialization
    void Start () {
        eName = type.enemyName;
        eMaxhealth = type.enemyHealth;
        eMaxStamina = type.enemyStamina;
        eMaxMana = type.enemyMana;
        eAttack = type.enemyAttack;
        eArmor = type.enemyArmor;
        eIntelligence = type.enemyIntelligence;
        eWeight = type.enemyWeight;
        eSpeed = type.enemySpeed; 

        eCurrentHealth = eMaxhealth;
        eCurrentStamina = eMaxStamina;
        eCurrentMana = eMaxMana; 
	}
	
	// Update is called once per frame
	void Update () {

	}

    public float CurrentHealth
    {
        get { return eCurrentHealth; }
        set { eCurrentHealth = value;  }
    }

    public float MaxHealth
    {
        get { return eMaxhealth; }
        set { eMaxhealth = value; }
    }

    public float CurrentStamina
    {
        get { return eCurrentStamina; }
        set { eCurrentStamina = value; }
    }

    public float MaxStamina
    {
        get { return eMaxStamina; }
        set { eMaxStamina = value; }
    }

    public float CurrentMana
    {
        get { return eCurrentMana; }
        set { eCurrentMana = value; }
    }

    public float MaxMana
    {
        get { return eMaxMana; }
        set { eMaxMana = value; }
    }

    public float Attack
    {
        get { return eAttack; }
        set { eAttack = value; }
    }

    public float Armor
    {
        get { return eArmor; }
        set { eArmor = value; }
    }

    public float Intelligence
    {
        get { return eIntelligence; }
        set { eIntelligence = value; }
    }

    public float Weight
    {
        get { return eWeight; }
        set { eWeight = value; }
    }

    public float Speed
    {
        get { return eSpeed; }
        set { eSpeed = value; }
    }

    public void ApplyAtkBuffMod(float mod)
    {
        atkbuffMod += mod;

    }

    public void ApplyInttBuffMod(float mod)
    {
        intBuffMod += mod;
    }

    public void ApplyArmorBuffMod(float mod)
    {
        armBuffMod += mod;
    }

    public void ApplySpeedBuffMod(float mod)
    {
        speedBuffMod += mod;
    }

    public void RemoveAtkBuffMod(float mod)
    {
        atkbuffMod -= mod;

    }

    public void RemoveInttBuffMod(float mod)
    {
        intBuffMod -= mod;
    }

    public void RemoveArmorBuffMod(float mod)
    {
        armBuffMod -= mod;
    }

    public void RemoveSpeedBuffMod(float mod)
    {
        speedBuffMod -= mod;
    }

    public void ApplyAtkDebuffMod(float mod)
    {
        atkDebuffMod += mod;

    }

    public void ApplyInttDebuffMod(float mod)
    {
        intDebuffMod += mod;
    }

    public void ApplyArmorDebuffMod(float mod)
    {
        armDeBuffMod += mod;
    }

    public void ApplySpeedDebuffMod(float mod)
    {
        speedDebuffMod += mod;
    }

    public void RemoveAtkDebuffMod(float mod)
    {
        atkDebuffMod -= mod;

    }

    public void RemoveInttDebuffMod(float mod)
    {
        intDebuffMod -= mod;
    }

    public void RemoveArmorDebuffMod(float mod)
    {
        armDeBuffMod -= mod;
    }

    public void RemoveSpeedDebuffMod(float mod)
    {
        speedDebuffMod -= mod;
    }

}
