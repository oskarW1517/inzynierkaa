using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TileAtlas", menuName = "Tile Atlas")]
public class TileAtlas : ScriptableObject
{
    [Header("Envirement")]
    public TileClass gravel;
    public TileClass dirt;
    public TileClass stone;

    [Header("Ores")]
    public TileClass coal;
    public TileClass iron;
    public TileClass brownIron;
    public TileClass silver;
    public TileClass gold;
    public TileClass emerald;
    public TileClass ruby;
    public TileClass diamond;



}
