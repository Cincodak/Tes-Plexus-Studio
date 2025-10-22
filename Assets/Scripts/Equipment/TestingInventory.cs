using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestingInventory : MonoBehaviour
{
    public Item _item;
    
    void Start()
    {
        InventoryManager._instance.Add(_item);
        gameObject.SetActive(false);
    }
}
