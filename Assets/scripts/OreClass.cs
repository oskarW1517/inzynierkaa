using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class OreClass
{
    public string name;
    [Range(0, 1)]
    public float frequency;//częstotliwość pojawiania się rudy
    [Range(0, 1)]
    public float size;  //wielkosć jednej żyły rudy
    public int maxSpawnHeight;//maksymalna wysokość pojawaiania sie 
    public Texture2D spreadTexture;//mapa rozmieszczenia rudy

    public int minPrice;//cena maksymalna
    public int curPrice;//cena w tym momęcie 
    public int maxPrice;//cena minimalna 
}
