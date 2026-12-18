using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class BiomeClass
{
    public string biomeName;
    public Color biomeCol;//kolor biomu
    public float rarity;//wpływa na częstotilosć pojawiania się biomu
    public int maxSpawnHeight;//określa maksymalną wysokość pojawainia sie biomu
    public TileAtlas biomesTiles;//bloki uzywane w biomie 
    public float caveFreq = 0.55f;

    [Header("Generation Settings")]
    public bool generateCaves = true;
    public float surfaceValue = 0.25f; //pomocnicze zmienne 
    public float heightMultiplier = 4f;

    [Header("Ore Settings")]
    public OreClass[] ores;//występujace rudy


}
