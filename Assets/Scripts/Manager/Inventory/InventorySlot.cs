using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour
{
    public Image _icon;
    public Button _removeButton;

    Item _item;

    public void AddItem(Item newItem)
    {
        _item = newItem;

        _icon.sprite = _item._iconItem;
        _icon.enabled = true;
        _removeButton.interactable = true;
    }

    public void ClearSlot()
    {
        _item = null;

        _icon.sprite = null;
        _icon.enabled = false;
        _removeButton.interactable = false;
    }

    public void RemoveItemFromInventory()
    {
        InventoryManager._instance.Remove(_item);
    }

    public void UseItem()
    {
        if (_item != null)
        {
            _item.Use();
        }
    }
}