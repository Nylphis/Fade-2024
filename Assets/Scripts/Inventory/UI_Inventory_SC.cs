using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_Inventory_SC : MonoBehaviour
{
    private Inventory_SC inventory;

    private void Awake()
    {
        
    }

    public void SetInventory(Inventory_SC inventory)
    {
        this.inventory = inventory;
    }

    private void RefreshInventoryItems()
    {
        
    }
}
