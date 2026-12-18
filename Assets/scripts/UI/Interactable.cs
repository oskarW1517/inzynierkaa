using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
public class Interactable : MonoBehaviour
{

    public GameObject gas;
    public GameObject ore;
    public GameObject upgrade;

    public GameObject CanvasGasStation;
    public GameObject CanvasOreStation;
    public GameObject CanvasUpgradeStation;

    bool isInGas;
    bool isInOre;
    bool isInUpgrade;

    bool showingGas = true;
    bool showingOre = true;
    bool showingUpgrade = true;

    public Inventory inventory;
    public TerrainGeneration terrainGenerator;

    private string itemName;
    private int itemQuantity;
    private int itemPrice;
    private Sprite itemSprite;

    public OreStation OreStation;
    public PlayerStats playerStats;


    void Update()
    {

        if (Input.GetKeyDown(KeyCode.E))                //kliknięcie e 
        {
            isInGas = gas.GetComponent<GasStation>().isInGasStation;
            if (isInGas)    //jeżeli gracz ma styczność z kolizją GasStation 
            {
                showingGas = !showingGas;
                CanvasGasStation.SetActive(!showingGas);//przełącz między aktywną i nieaktywną
            }

            isInOre = ore.GetComponent<OreStation>().isInOreStation;
            if (isInOre)
            {
                showingOre = !showingOre;
                CanvasOreStation.SetActive(!showingOre);
                ClearOreStation();
                OreStationBuild();
                //SortOreStationSlotsByCurPrice();

            }

            isInUpgrade = upgrade.GetComponent<UpgradeStation>().isInUpgradeStation;
            if (isInUpgrade)
            {
                showingUpgrade = !showingUpgrade;
                CanvasUpgradeStation.SetActive(!showingUpgrade);

            }
        }

    }


    void OreStationBuild()
    {
        for (int x = 0; x < inventory.inventoryWidth; ++x)
        {
            for (int y = 0; y < inventory.inventoryHeight; ++y)//dla każdego slotu w ekipunku
            {
                if (inventory.inventorySlots[x, y] != null)             //który nie jest pusty 
                {
                    if (inventory.inventorySlots[x, y].item.itemType == ItemClass.ItemType.block)
                    {                                                   //dla każdego bloku w eq
                        itemName = inventory.inventorySlots[x, y].item.itemName;
                        itemQuantity = inventory.inventorySlots[x, y].quantity;
                        itemSprite = inventory.inventorySlots[x, y].item.sprite;
                        for (int i = 0; i < terrainGenerator.ores.Length; ++i)//dla każdego ora 
                        {
                            if (itemName == terrainGenerator.ores[i].name)//sprawdz czy to nie ten 
                            {
                                itemPrice = terrainGenerator.ores[i].curPrice;
                            }
                        }
                        AddToOreStationObeject(itemSprite, itemName, itemQuantity, itemPrice);//wstaw do OreStation
                    }
                }
            }
        }
    }

    void AddToOreStationObeject(Sprite itemSprite, string itemName, int itemQuantity, int itemPrice)
    {
        for (int i = 0; i < OreStation.OreStationSlots.Length; ++i)
        {
            if (OreStation.OreStationSlots[i].transform.GetChild(1).GetComponent<TextMeshProUGUI>().text == "Ore Type")
            {//jesli slot jest pusty to dadaj informacje o itemach do z ekwipunku do slotu
                OreStation.OreStationSlots[i].SetActive(true);
                OreStation.OreStationSlots[i].transform.GetChild(0).GetComponent<Image>().enabled = true;
                OreStation.OreStationSlots[i].transform.GetChild(0).GetComponent<Image>().sprite = itemSprite;
                OreStation.OreStationSlots[i].transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = itemName;
                OreStation.OreStationSlots[i].transform.GetChild(1).GetComponent<TextMeshProUGUI>().enabled = true;
                OreStation.OreStationSlots[i].transform.GetChild(2).GetComponent<TextMeshProUGUI>().text
                                 = itemQuantity + " * " + itemPrice + " = " + itemQuantity * itemPrice;
                OreStation.OreStationSlots[i].transform.GetChild(2).GetComponent<TextMeshProUGUI>().enabled = true;
                break;
            }
            else if (itemName == OreStation.OreStationSlots[i].transform.GetChild(2).GetComponent<TextMeshProUGUI>().text)
            {//jeżeli jest zajete przez ten sam item to dodaj ilość
                string[] text = OreStation.OreStationSlots[i].transform.GetChild(2).GetComponent<TextMeshProUGUI>().text.Split(' ');
                int quantity = int.Parse(text[0]) + itemQuantity;
                OreStation.OreStationSlots[i].transform.GetChild(2).GetComponent<TextMeshProUGUI>().text
                                            = quantity + " * " + itemPrice + " = " + quantity * itemPrice;
            }
        }
    }

    void ClearOreStation()
    {
        for (int i = 0; i < OreStation.OreStationSlots.Length; ++i)
        {
            OreStation.OreStationSlots[i].SetActive(false);

            OreStation.OreStationSlots[i].transform.GetChild(0).GetComponent<Image>().enabled = false;
            OreStation.OreStationSlots[i].transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "Ore Type";
            OreStation.OreStationSlots[i].transform.GetChild(1).GetComponent<TextMeshProUGUI>().enabled = false;

            OreStation.OreStationSlots[i].transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = "";
            OreStation.OreStationSlots[i].transform.GetChild(2).GetComponent<TextMeshProUGUI>().enabled = false;
        }
    }


    void RefreshOreStation()
    {
        ClearOreStation();
        OreStationBuild();
        //SortOreStationSlotsByCurPrice();
    }

    public void SortOreStationSlotsByCurPrice()
    { // Sortowanie slotów stacji rudy według aktualnej ceny
        for (int i = 0; i < OreStation.OreStationSlots.Length - 1; i++)
        {
            for (int j = 0; j < OreStation.OreStationSlots.Length - 1; j++)
            {
                string curPriceText1 = OreStation.OreStationSlots[j].transform.GetChild(2).GetComponent<TextMeshProUGUI>().text;
                string[] text1 = curPriceText1.Split(' ');
                int curPrice1 = int.Parse(text1[text1.Length - 1]);
                string curPriceText2 = OreStation.OreStationSlots[j + 1].transform.GetChild(2).GetComponent<TextMeshProUGUI>().text;
                string[] text2 = curPriceText2.Split(' ');
                int curPrice2 = int.Parse(text2[text2.Length - 1]);
                if (curPrice1 < curPrice2)
                {// Zamiana miejscami
                    GameObject temp = OreStation.OreStationSlots[j];
                    OreStation.OreStationSlots[j] = OreStation.OreStationSlots[j + 1];
                    OreStation.OreStationSlots[j + 1] = temp;
                }
            }
        }
        for (int i = 0; i < OreStation.OreStationSlots.Length; i++)
        {// Aktualizacja pozycji slotów na Canvasie
            OreStation.OreStationSlots[i].transform.SetSiblingIndex(i);
        }
    }

    void OnButtonClickSellAll()
    {
        int sum = 0;
        for (int i = 0; i < OreStation.OreStationSlots.Length; ++i)//dla każdego slotu
        {
            if (OreStation.OreStationSlots[i].activeSelf) // Sprawdzamy czy slot jest aktywny, czyli zajęty
            {
                // Pobieramy informacje o sprzedawanym przedmiocie
                string itemName = OreStation.OreStationSlots[i].transform.GetChild(1).GetComponent<TextMeshProUGUI>().text;
                string[] text = OreStation.OreStationSlots[i].transform.GetChild(2).GetComponent<TextMeshProUGUI>().text.Split(' ');
                int quantity = int.Parse(text[0]);
                int itemPrice = int.Parse(text[4]);
                sum += itemPrice;//suma wartości sprzedanych 
            }
        }
        playerStats.AddMoney(sum);//pieniędzy do gracza
        ClearOreStation();
        inventory.RemoveAllBlockTypeItemsFromInventory();   //usuwanie wszystkich bloków z ekwipunku
    }

    public void OnButtonClickSellOneItemThatIsSameAsButtonParent()
    {
        GameObject clickedButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;

        // Pobiera informacje o sprzedawanym przedmiocie
        string itemName = clickedButton.transform.parent.GetChild(1).GetComponent<TextMeshProUGUI>().text;
        string[] text = clickedButton.transform.parent.GetChild(2).GetComponent<TextMeshProUGUI>().text.Split(' ');
        int quantity = int.Parse(text[0]);
        int itemPrice = int.Parse(text[4]);

        playerStats.AddMoney(itemPrice);
        clickedButton.transform.parent.GetChild(2).GetComponent<TextMeshProUGUI>().text = (quantity - 1) + " * " + itemPrice + " = " + (quantity - 1) * itemPrice;

        if (quantity - 1 == 0)
        {
            clickedButton.transform.parent.gameObject.SetActive(false);
        }
        inventory.RemoveByItemName(itemName);
    }

    public void OnButtonClickSetHealthToMax()
    {
        playerStats.SetCurHealth(playerStats.maxHealth);
    }

    public void OnButtonClickSetFuelToMax()
    {
        playerStats.SetCurFuel(playerStats.maxFuel);
    }

    public void OnButtonClickAdd5Fuel()
    {
        playerStats.AddCurFuel(5);
    }

    public void OnButtonClickAdd10Fuel()
    {
        playerStats.AddCurFuel(10);
    }

    public void OnButtonClickSetMSLVL1()
    {
        if (playerStats.money >= 200)
        {
            playerStats.AddMoney(-200);
            playerStats.SetCurMovmentSpeed(15);
        }
    }

    public void OnButtonClickSetMSLVL2()
    {
        if (playerStats.money >= 1000)
        {
            playerStats.AddMoney(-1000);
            playerStats.SetCurMovmentSpeed(20);
        }
    }

    public void OnButtonClickSetInventorySizeLVL1()
    {
        if (playerStats.money >= 200)
        {
            playerStats.AddMoney(-200);
            inventory.SetInventoryLVL(1);
        }
    }

    public void OnButtonClickSetMaxFuelLVL4()
    {
        if (playerStats.money >= 50000)
        {
            playerStats.AddMoney(-50000);
            playerStats.SetMaxFuel(1000);
        }
    }
}

