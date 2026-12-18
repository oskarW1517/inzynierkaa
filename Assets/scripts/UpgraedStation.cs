using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeStation : MonoBehaviour
{
    public bool isInUpgradeStation = false;

    public GameObject CanvasUpgradeStation;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isInUpgradeStation = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isInUpgradeStation = false;
            CanvasUpgradeStation.SetActive(false);
        }
    }
}


