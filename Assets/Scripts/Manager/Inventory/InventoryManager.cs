using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    #region Singleton
    public static InventoryManager _instance;

    void Awake()
    {
        _instance = this;
    }
    #endregion

    public delegate void OnItemChanged();
    public OnItemChanged onItemChangedCallback;

    public int _space = 10;

    public List<Item> _items = new List<Item>();

    public void Add(Item item)
    {
        if (item.ShowInInventory)
        {
            if (_items.Count >= _space)
            {
                Debug.Log("Not Enought Room.");
                return;
            }

            _items.Add(item);

            if (onItemChangedCallback != null)
                onItemChangedCallback.Invoke();
        }
    }

    public void Remove(Item item)
    {
        _items.Remove(item);

        if (onItemChangedCallback != null)
            onItemChangedCallback.Invoke();
    }
}
