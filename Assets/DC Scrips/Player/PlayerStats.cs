using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour {

    public Classes playerClassType;
    public string playerName = string.Empty;
    public string playerClass = string.Empty;
    public float playerCurrentHealth;
    protected float playerMaxHealth = 0;
    protected float playerArmor = 0;
    public float playerCurrentStamina = 0;
    public float playerMaxStamina = 0;
    public float playerCurrentMana = 0;
    public float playerMaxMana = 0;
    protected float playerBaseIntelligence = 0;
    protected float playerCurrentIntelligence = 0;
    protected float playerBaseAttack = 0;
    public float playerCurrentAttack = 0;
    public float playerFinalDmg;
    public float playerAttackNumberTotal;
    public float weapAtt;
    public float weapIntell;
    public float armorF;
    public float weightF;
    public float buffMod = 0;
    public float debuffMod = 0;
    float atkbuffMod = 0;
    float intBuffMod = 0;
    float armBuffMod = 0;
    float atkDebuffMod = 0;
    float intDebuffMod = 0;
    float armDeBuffMod = 0;
    float speedBuffMod = 0;
    float speedDebuffMod = 0;
    protected float playerWeight = 0;
    public float playerSpeed = 0;
    public bool usesAtk;
    public bool usesInt; 
    public bool recoveringMana = false;
    public bool recoveringStamina = false;
    public bool sprinting;
    public bool concentrating; 



    void Start()
    {
        playerMaxHealth = playerClassType.MaxHealth;
        playerCurrentHealth = playerMaxHealth;
        playerMaxStamina = playerClassType.MaxStamina;
        playerCurrentStamina = playerMaxStamina;
        playerMaxMana = playerClassType.MaxMana;
        playerCurrentMana = playerMaxMana;
        playerBaseIntelligence = playerClassType.Intelligence;
        playerCurrentIntelligence = playerBaseIntelligence + weapIntell;
        playerBaseAttack = playerClassType.Attack;
        playerCurrentAttack = playerBaseAttack + weapAtt;
        playerWeight = playerClassType.Weight;
        playerSpeed = playerClassType.Speed;
        playerAttackNumberTotal = playerClassType.NumberOfAttacks;

    }

    private void Update()
    {
        playerCurrentIntelligence = playerBaseIntelligence + weapIntell + intBuffMod - intDebuffMod;
        playerCurrentAttack = playerBaseAttack + weapAtt + atkbuffMod - atkDebuffMod;
        playerArmor = playerClassType.Armor + armorF + armBuffMod - armDeBuffMod;
        playerWeight = playerClassType.Weight + weightF;
        playerSpeed = Mathf.Max(playerClassType.Speed - playerWeight + speedBuffMod - speedDebuffMod, 0);

        if (usesAtk)
        {
            playerFinalDmg = CurrentAttack;
        }

        else if(usesInt)
        {
            playerFinalDmg = CurrentIntelligence;
        }

        else if(usesInt && usesAtk)
        {
            playerFinalDmg = (CurrentAttack /2) + (CurrentIntelligence/2); 
        }

        if(CurrentMana < MaxMana & !recoveringMana & !concentrating)
        {
            recoveringMana = true;
            InvokeRepeating("RecoverMana", 0, 1);
        }

        else if(CurrentMana >= MaxMana)
        {
            recoveringMana = false;
            CurrentMana = MaxMana;
            CancelInvoke("RecoverMana"); 
        }

        if(CurrentStamina < MaxStamina & !recoveringStamina & !sprinting)
        {
            recoveringStamina = true;
            InvokeRepeating("RecoverStamina", 0, 1);
        }

        else if(CurrentStamina >= MaxStamina)
        {
            recoveringStamina = false;
            CurrentStamina = MaxStamina;
            CancelInvoke("RecoverStamina");
        }


    }

    public string PlayerName
    {
        get { return playerName; }
        set { playerName = value; }
    }

    public string ClassName
    {
        get { return playerClassType.ClassName; }

    }



    public float CurrentHealth
    {
        get { return playerCurrentHealth; }
        set { playerCurrentHealth = value; }
    }

    public float MaxHealth
    {
        get { return playerMaxHealth; }
        set { playerMaxHealth = value; }
    }

    public float Armor
    {
        get { return playerArmor; }
        set { playerArmor = value; }
    }

    public float CurrentStamina
    {
        get { return playerCurrentStamina; }
        set { playerCurrentStamina = value; }
    }

    public float MaxStamina
    {
        get { return playerMaxStamina; }
        set { playerMaxStamina = value; }
    }

    public float CurrentMana
    {
        get { return playerCurrentMana; }
        set { playerCurrentMana = value; }
    }

    public float MaxMana
    {
        get { return playerMaxMana; }
        set { playerMaxMana = value; }
    }

    public float BaseIntelligence
    {
        get { return playerBaseIntelligence; }
        set { playerBaseIntelligence = value; }
    }

    public float CurrentIntelligence
    {
        get { return playerCurrentIntelligence; }
        set { playerCurrentIntelligence = value; }
    }

    public float BaseAttack
    {
        get { return playerBaseAttack; }
        set { playerBaseAttack = value; }
    }

    public float CurrentAttack
    {
        get { return playerCurrentAttack;  }
        set { playerCurrentAttack = value; }
    }

    public float Weight
    {
        get { return playerWeight; }
        set { playerWeight = value; }
    }

    public float Speed
    {
        get { return playerSpeed; }
        set { playerSpeed = value; }
    }

    public void BuffModifier(float buff)
    {
        buffMod = buff;
    }

    public void DebuffModifier(float debuff)
    {
        debuffMod = debuff;
    }

    public void ChangeAttack(float modifier)
    {
        weapAtt = modifier;
    }

    public void ChangeIntelligence(float modifier)
    {
        weapIntell = modifier;
    }

    public void ChangeStamina(float modifier)
    {
        CurrentStamina = CurrentStamina - modifier; 
    }

    public void ChangeMana(float modifier)
    {
        CurrentMana = CurrentMana - modifier;
    }

    public void ChangeArmor(float modifier)
    {
        armorF = modifier;
    }

    public void ChangeWeight(float modifier)
    {
        weightF = modifier; 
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

    public void RecoverStamina()
    {
        CurrentStamina = CurrentStamina + 10;
    }

    public void RecoverMana()
    {

        CurrentMana = CurrentMana + 10;
    }

}

















