
using UnityEngine;

[CreateAssetMenu(fileName = "newtileclass", menuName = "Tile Class")]
public class TileClass : ScriptableObject
{
    public string tileName;
    public TileClass wallVariant;
    public Sprite[] tileSprites;   //grafika kratki
    public bool isStackable = true;//możliowść posiadania wilu 
                                   //sztuk w jedenj przstrzeni ekwipunku
    public int Position = 7;                                                                //warstwy 7=BackGround 10=Ground
    public bool tileDrop = false;//możliwość zebrania bloków
    public int hardness;   //wpływa na długość niszczenia bloku

}
