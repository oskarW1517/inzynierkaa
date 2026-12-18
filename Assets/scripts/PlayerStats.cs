using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//using UnityEngine.UIElements;

public class PlayerStats : MonoBehaviour
{
    public int curHealth;
    public int maxHealth;

    public double curFuel;
    public double maxFuel;

    public long money;

    public int movemnetSpeed;
    public int diggingSpeed;
    public int flyingSpeed;

    public double curTemperature;
    public double criticalTemperature;

    public int armor;
    public int fallDamege;
    public int inventorySize;
    public int Weight;

    public double fuelConsumption;

    public Slider healthSlider;
    public Slider fuelSlider;
    public Text moneyText;

    private int temp = 0;

    void UpdateHealthBar()
    {
        healthSlider.maxValue = maxHealth;
        healthSlider.value = curHealth;
    }

    void UpdateFuelBar()
    {
        fuelSlider.maxValue = (float)maxFuel;
        fuelSlider.value = (float)curFuel;
    }
    void UpdateMoney()
    {
        moneyText.text = money.ToString();

    }

    void Awake()
    {
        maxHealth = 100;
        maxFuel = 100;

        curHealth = maxHealth;
        curFuel = maxFuel;


    }

    void FixedUpdate()
    {
        if (temp == 10)
        {
            AddCurFuel(-0.01);
            temp = 0;
        }
        temp++;
    }

    public void AddHealth(int addedHealth)
    {
        curHealth += addedHealth;
        //Debug.Log("Added " + addedHealth + " Current Health : " + curHealth);
        UpdateHealthBar();
    }

    public void SetCurHealth(int newCurHealth)
    {
        curHealth = newCurHealth;
        UpdateHealthBar();
    }

    public void AddMaxHealth(int addMaxHealth)
    {
        maxHealth += addMaxHealth;
        UpdateHealthBar();
    }

    public void SetMaxHealth(int newMaxHealth)
    {
        maxHealth = newMaxHealth;
        UpdateHealthBar();
    }

    public void AddCurFuel(double addedFuel)
    {
        curFuel += addedFuel;
        //Debug.Log("Added " + addedFuel + " Current Fuel : " + curFuel);

        UpdateFuelBar();
    }

    public void SetCurFuel(double newCurFuel)
    {
        curFuel = newCurFuel;
        UpdateFuelBar();
    }

    public void AddMaxfuel(double addMaxFuel)
    {
        maxFuel += addMaxFuel;
        UpdateFuelBar();
    }

    public void SetMaxFuel(double newMaxFuel)
    {
        maxFuel = newMaxFuel;
        UpdateFuelBar();
    }


    public void SetMovemnetSpeed(int newMovemnetSpeed)
    {
        movemnetSpeed = newMovemnetSpeed;
    }

    public void SetDiggingSpeed(int newDiggingSpeed)
    {
        diggingSpeed = newDiggingSpeed;
    }

    public void SetFlyingSpeed(int newFlyingSpeed)
    {
        flyingSpeed = newFlyingSpeed;
    }

    public void AddMoney(long addedMoney)
    {
        money += addedMoney;
        UpdateMoney();
    }

    public void SetMoney(long newMoney)
    {
        money = newMoney;
        UpdateMoney();
    }

    public void SetCurMovmentSpeed(int newCurMovmentSpeed)
    {
        movemnetSpeed = newCurMovmentSpeed;
    }

}

