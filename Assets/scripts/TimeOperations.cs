using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class TimeOperations : MonoBehaviour
{
    public TerrainGeneration terrainGenerator;

    int minute = 0;
    public int hour = 0;
    public int day = 0;

    public int hourInDay = 24;
    public int framesInHour = 1250; // dzień jest co 5minut mniejwiecej, godzina jest co 50sekund mniejwiecej

    private int oresNumber;

    public int dailyMarketChange = 5;

    System.Random systemRandom = new System.Random();
    int[] bits = new int[50];

    void Start()
    {
        oresNumber = terrainGenerator.ores.Length;
    }

    void FixedUpdate()
    {
        minute++;
        if (minute == framesInHour)
        {
            hour++;
            minute = 0;

            if (hour == hourInDay)
            {
                day++;
                hour = 0;

                DailyPriceChange();
            }
        }
    }


    public void DailyPriceChange()
    {
        GenerateRandomBits();
        for (int i = 0; i < oresNumber; ++i)
        {
            if (bits[i] == 1 && terrainGenerator.ores[i].curPrice < terrainGenerator.ores[i].maxPrice)
            {
                terrainGenerator.ores[i].curPrice += dailyMarketChange % terrainGenerator.ores[i].curPrice;
            }
            else if (terrainGenerator.ores[i].curPrice > terrainGenerator.ores[i].minPrice)
            {
                terrainGenerator.ores[i].curPrice -= dailyMarketChange % terrainGenerator.ores[i].curPrice;
            }

        }
    }

    private void GenerateRandomBits()
    {

        // Generowanie losowych zer i jedynek
        for (int i = 0; i < bits.Length; i++)
        {
            bits[i] = systemRandom.Next(2); // 0 lub 1
        }
    }
}