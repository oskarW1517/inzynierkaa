using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OreStation : MonoBehaviour
{
    public bool isInOreStation = false;

    public GameObject CanvasOreStation;

    public TerrainGeneration terrainGenerator;
    private int oresNumber;
    public GameObject[] OreStationSlots;
    public GameObject OreStationSlotPrefab;



    void Start()
    {
        oresNumber = terrainGenerator.ores.Length;
        OreStationSlots = new GameObject[oresNumber];

        Setup();


    }

    void Setup()
    {
        for (int i = 0; i < 37; ++i)    //tworzy 37 slotow na ore bo tyle maksymalnie będzie potrzebne 
        {
            GameObject OreStationSlot = Instantiate(OreStationSlotPrefab, //odnajduje opowieni element, to tez sie da lepiej zrobić
            CanvasOreStation.transform.GetChild(1).transform.GetChild(0).transform.GetChild(0).transform.GetChild(0).transform);
            OreStationSlot.SetActive(false);
            OreStationSlots[i] = OreStationSlot;


            //OreStationSlots[i] = null;

        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isInOreStation = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isInOreStation = false;
            CanvasOreStation.SetActive(false);
        }
    }
}


