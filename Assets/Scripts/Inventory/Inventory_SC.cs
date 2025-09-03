using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory_SC
{
    private List<Item_SC> itemList;

    public Inventory_SC()
    {
        itemList = new List<Item_SC>();
        
        AddItem(new Item_SC{itemType = Item_SC.ItemType.Sword, amount = 1});
        Debug.Log(itemList.Count);
    }

    public void AddItem(Item_SC item)
    {
        itemList.Add(item);
    }

    public List<Item_SC> GetItemList()
    {
        return itemList;
    }
}
