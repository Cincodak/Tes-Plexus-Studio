using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public GameObject _inventoryUI;
    public Transform _itemParent;

    InventoryManager _inventoryManager;

    void Start()
    {
        _inventoryManager = InventoryManager._instance;
        _inventoryManager.onItemChangedCallback += UpdateUI;
    }

    void Update()
    {
        // input open inventory
        if (PlayerStateManager._instance._openUI)
        {
            _inventoryUI.SetActive(true);
            UpdateUI();
        }
    }

    public void UpdateUI()
    {
        InventorySlot[] slots = GetComponentsInChildren<InventorySlot>();

        for(int i = 0; i < slots.Length; i++)
        {
            if (i < _inventoryManager._items.Count)
                slots[i].AddItem(_inventoryManager._items[i]);
            else
                slots[i].ClearSlot();
        }
    }
}