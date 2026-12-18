using System.Linq.Expressions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ItemClass
{
    public enum ItemType
    { block, tool };
    public enum ToolType   //przedmioty użytkowe                                                                       //zmienić nazwe na UtilityType czy cos
    { gasTank, dynamite };
    public ItemType itemType;
    public ToolType toolType;
    public TileClass tile;
    public ToolClass tool;

    public string itemName;
    public Sprite sprite;       //grafika 
    public bool isStackable;//możliowść posiadania wilu 
                            //sztuk w jedenj przstrzeni ekwipunku
    public ItemClass(TileClass _tile)   //podklasa bloku
    {
        itemName = _tile.tileName;
        sprite = _tile.tileSprites[0];
        isStackable = _tile.isStackable;
        itemType = ItemType.block;
        tile = _tile;
    }
    public ItemClass(ToolClass _tool)//podklasa przedmiotu użytkowego
    {
        itemName = _tool.name;
        sprite = _tool.sprite;
        isStackable = false;
        itemType = ItemType.tool;
        toolType = _tool.toolType;
        tool = _tool;
    }

}

