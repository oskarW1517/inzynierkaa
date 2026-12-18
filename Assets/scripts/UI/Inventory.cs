using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public int stackLimit = 10;
    public ToolClass tool;

    public Vector2 offset;
    public Vector2 multiplayer;
    public GameObject inventoryUI;
    public GameObject inventorySlotPrefab;

    public int InventoryLVL;
    public int inventoryWidth;
    public int inventoryHeight;
    public InventorySlot[,] inventorySlots;
    public GameObject[,] uiSlots;

    private void Start()
    {
        inventorySlots = new InventorySlot[inventoryWidth, inventoryHeight];
        uiSlots = new GameObject[inventoryWidth, inventoryHeight];

        SetupUI();
        UpdateInventoryUI();

        Add(new ItemClass(tool));
        Add(new ItemClass(tool));
        Add(new ItemClass(tool));
        Remove(new ItemClass(tool));

    }

    void SetupUI()
    {
        for (int x = 0; x < inventoryWidth; ++x)
        {
            for (int y = 0; y < inventoryHeight; ++y)
            {
                GameObject inventorySlot = Instantiate(inventorySlotPrefab, inventoryUI.transform.GetChild(0).transform);
                inventorySlot.GetComponent<RectTransform>().localPosition =
                                            new Vector3((x * multiplayer.x) + offset.x, (y * multiplayer.y) + offset.y);
                uiSlots[x, y] = inventorySlot;
                inventorySlots[x, y] = null;
            }
        }
    }

    void UpdateInventoryUI()
    {
        for (int x = 0; x < inventoryWidth; ++x)
        {
            for (int y = 0; y < inventoryHeight; ++y)
            {
                if (inventorySlots[x, y] == null)
                {
                    uiSlots[x, y].transform.GetChild(0).GetComponent<Image>().sprite = null;
                    uiSlots[x, y].transform.GetChild(0).GetComponent<Image>().enabled = false;

                    uiSlots[x, y].transform.GetChild(1).GetComponent<Text>().text = "0";
                    uiSlots[x, y].transform.GetChild(1).GetComponent<Text>().enabled = false;
                }
                else
                {
                    uiSlots[x, y].transform.GetChild(0).GetComponent<Image>().enabled = true;
                    uiSlots[x, y].transform.GetChild(0).GetComponent<Image>().sprite = inventorySlots[x, y].item.sprite;

                    uiSlots[x, y].transform.GetChild(1).GetComponent<Text>().text = inventorySlots[x, y].quantity.ToString();
                    uiSlots[x, y].transform.GetChild(1).GetComponent<Text>().enabled = true;
                }
            }
        }
    }

    public bool Add(ItemClass item)
    {
        Vector2Int itemPos = Contains(item);
        bool added = false;
        if (itemPos != Vector2Int.one * -1)
        {
            inventorySlots[itemPos.x, itemPos.y].quantity += 1;
            added = true;
        }
        if (!added)
        {
            for (int y = inventoryHeight - 1; y >= 0; --y)
            {
                if (added)
                    break;
                for (int x = 0; x < inventoryWidth; ++x)
                {
                    if (inventorySlots[x, y] == null)  //jeśli slot jest pusty
                    {
                        inventorySlots[x, y] = new InventorySlot { item = item, position = new Vector2Int(x, y), quantity = 1 };
                        added = true;
                        break;
                    }
                }
            }
        }
        UpdateInventoryUI();
        return added;
    }


    public bool Remove(ItemClass item)
    {

        for (int y = inventoryHeight - 1; y >= 0; --y)
        {
            for (int x = 0; x < inventoryWidth; ++x)
            {
                if (inventorySlots[x, y].item.itemName == item.itemName)
                {
                    inventorySlots[x, y].quantity -= 1;
                    if (inventorySlots[x, y].quantity == 0)
                    {
                        inventorySlots[x, y] = null;
                    }

                    UpdateInventoryUI();
                    return true;
                }
            }
        }
        return false;
    }

    public void RemoveByItemName(string itemName)
    {
        for (int y = inventoryHeight - 1; y >= 0; --y)
        {
            for (int x = 0; x < inventoryWidth; ++x)
            {
                if (inventorySlots[x, y] != null && inventorySlots[x, y].item.itemName == itemName)
                {
                    inventorySlots[x, y] = null;
                }
            }
        }
        UpdateInventoryUI();
    }

    public Vector2Int Contains(ItemClass item)      // sprawdza czy miejsce w eq jest wolne 
    {
        for (int y = inventoryHeight - 1; y >= 0; --y)
        {
            for (int x = 0; x < inventoryWidth; ++x)
            {
                if (inventorySlots[x, y] != null)
                {
                    if (inventorySlots[x, y].item.itemName == item.itemName)
                    {
                        if (item.isStackable && inventorySlots[x, y].quantity < stackLimit)
                        {
                            return new Vector2Int(x, y);
                        }
                    }
                }
            }
        }

        return Vector2Int.one * -1;
    }

    public void RemoveAllBlockTypeItemsFromInventory()
    {
        for (int y = inventoryHeight - 1; y >= 0; --y)
        {
            for (int x = 0; x < inventoryWidth; ++x)
            {
                if (inventorySlots[x, y] != null && inventorySlots[x, y].item.itemType == ItemClass.ItemType.block)
                {
                    inventorySlots[x, y] = null;
                }
            }
        }
        UpdateInventoryUI();
    }

    public void SortInventoryByType()
    {
        List<ItemClass> blockItems = new List<ItemClass>();
        List<ItemClass> toolItems = new List<ItemClass>();

        // Podział przedmiotów na bloki i narzędzia
        for (int y = inventoryHeight - 1; y >= 0; --y)
        {
            for (int x = 0; x < inventoryWidth; ++x)
            {
                if (inventorySlots[x, y] != null)
                {
                    if (inventorySlots[x, y].item.itemType == ItemClass.ItemType.block)
                    {
                        blockItems.Add(inventorySlots[x, y].item);
                        inventorySlots[x, y] = null;
                    }
                    else if (inventorySlots[x, y].item.itemType == ItemClass.ItemType.tool)
                    {
                        toolItems.Add(inventorySlots[x, y].item);
                        inventorySlots[x, y] = null;
                    }
                }
            }
        }

        // Sortowanie przedmiotów blokowych po nazwie
        blockItems.Sort((item1, item2) => item1.itemName.CompareTo(item2.itemName));

        // Sortowanie narzędzi po nazwie
        toolItems.Sort((item1, item2) => item1.itemName.CompareTo(item2.itemName));

        // Umieszczanie przedmiotów z powrotem w ekwipunku
        int blockIndex = 0;
        int toolIndex = 0;

        for (int y = inventoryHeight - 1; y >= 0; --y)
        {
            for (int x = 0; x < inventoryWidth; ++x)
            {
                if (blockIndex < blockItems.Count)
                {
                    inventorySlots[x, y] = new InventorySlot { item = blockItems[blockIndex], position = new Vector2Int(x, y), quantity = 1 };
                    blockIndex++;
                }
                else if (toolIndex < toolItems.Count)
                {
                    inventorySlots[x, y] = new InventorySlot { item = toolItems[toolIndex], position = new Vector2Int(x, y), quantity = 1 };
                    toolIndex++;
                }
            }
        }

        UpdateInventoryUI();
    }


    public void SetInventoryLVL(int lvl)//trza zrobić
    {
        InventoryLVL = lvl;
        inventoryWidth = 2;
        inventoryHeight = 2;
    }


}
