using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour {

    public Classes playerClassType;
    public string playerName = string.Empty;
    public string playerClass = string.Empty;
    public float playerCurrentHealth;
    protected float playerMaxHealth = 0;
    protected int playerArmor = 0;
    public float playerCurrentStamina = 0;
    public float playerMaxStamina = 0;
    public float playerCurrentMana = 0;
    public float playerMaxMana = 0;
    protected int playerBaseIntelligence = 0;
    protected int playerCurrentIntelligence = 0;
    protected int playerBaseAttack = 0;
    public int playerCurrentAttack = 0;
    public int playerFinalDmg; 
    public int weapAtt;
    public int weapIntt;
    public int armorInt;
    public int weightInt;
    public int buffMod = 0; 
    int atkbuffMod = 0;
    int intBuffMod = 0;
    int armBuffMod = 0;
    int speedBuffMod = 0; 
    protected int playerWeight = 0;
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
        playerCurrentIntelligence = playerBaseIntelligence + weapIntt;
        playerBaseAttack = playerClassType.Attack;
        playerCurrentAttack = playerBaseAttack + weapAtt;
        playerWeight = playerClassType.Weight;
        playerSpeed = playerClassType.Speed;

    }

    private void Update()
    {
        playerCurrentIntelligence = playerBaseIntelligence + weapIntt + intBuffMod;
        playerCurrentAttack = playerBaseAttack + weapAtt + atkbuffMod;
        playerArmor = playerClassType.Armor + armorInt + armBuffMod;
        playerSpeed = playerClassType.Speed + speedBuffMod;
        playerWeight = playerClassType.Weight + weightInt;
        
        if(usesAtk)
        {
            playerFinalDmg = CurrentAttack;
        }

        else if(usesInt)
        {
            playerFinalDmg = CurrentIntelligence;
        }

        else if(usesInt && usesAtk)
        {
            playerFinalDmg = CurrentAttack + CurrentIntelligence; 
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

    public int Armor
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

    public int BaseIntelligence
    {
        get { return playerBaseIntelligence; }
        set { playerBaseIntelligence = value; }
    }

    public int CurrentIntelligence
    {
        get { return playerCurrentIntelligence; }
        set { playerCurrentIntelligence = value; }
    }

    public int BaseAttack
    {
        get { return playerBaseAttack; }
        set { playerBaseAttack = value; }
    }

    public int CurrentAttack
    {
        get { return playerCurrentAttack;  }
        set { playerCurrentAttack = value; }
    }

    public int Weight
    {
        get { return playerWeight; }
        set { playerWeight = value; }
    }

    public float Speed
    {
        get { return playerSpeed; }
        set { playerSpeed = value; }
    }

    public void BuffModifier(int buff)
    {
        buffMod = buff;
    }

    public void ChangeAttack(int modifier)
    {
        weapAtt = modifier;
    }

    public void ChangeIntelligence(int modifier)
    {
        weapIntt = modifier;
    }

    public void ChangeStamina(int modifier)
    {
        CurrentStamina = CurrentStamina - modifier; 
    }

    public void ChangeMana(int modifier)
    {
        CurrentMana = CurrentMana - modifier;
    }

    public void ChangeArmor(int modifier)
    {
        armorInt = modifier;
    }

    public void ChangeWeight(int modifier)
    {
        weightInt = modifier; 
    }

    public void ApplyAtkBuffMod()
    {
        atkbuffMod = buffMod;

    }

    public void ApplyInttBuffMod()
    {
        intBuffMod = buffMod;
    }

    public void ApplyArmorBuffMod()
    {
        armBuffMod = buffMod; 
    }

    public void ApplySpeedBuffMod()
    {
        speedBuffMod = buffMod; 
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

















