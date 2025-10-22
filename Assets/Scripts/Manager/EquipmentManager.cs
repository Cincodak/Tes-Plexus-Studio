using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    #region Singleton
    public static EquipmentManager _instance;

    void Awake()
    {
        _instance = this;
    }
    #endregion

    Equipment[] _currentEquipment;

    public delegate void OnEquipmentChanged(Equipment newItem, Equipment oldItem);
    public OnEquipmentChanged onEquipmentChanged;

    InventoryManager _inventoryManager;

    void Start()
    {
        _inventoryManager = InventoryManager._instance;

        int numSlots = System.Enum.GetNames(typeof(EquipmentClass)).Length;
        _currentEquipment = new Equipment[numSlots];
    }

    public void Equip(Equipment newItem)
    {
        int slotIndex = (int)newItem._equipmentClass;


        Equipment oldItem = null;

        if (_currentEquipment[slotIndex] != null)
        {
            
            oldItem = _currentEquipment[slotIndex];
            _inventoryManager.Add(oldItem);
        }

        if (onEquipmentChanged != null)
        {
            onEquipmentChanged.Invoke(newItem, oldItem);
        }

        _currentEquipment[slotIndex] = newItem;
        UIManager._instance._equipmentImage[slotIndex].sprite = _currentEquipment[slotIndex]._iconItem;
    }

    public void Unequip(int slotIndex)
    {
        if (_currentEquipment[slotIndex] != null)
        {
            Equipment oldItem = _currentEquipment[slotIndex];
            _inventoryManager.Add(oldItem);

            _currentEquipment[slotIndex] = null;
            UIManager._instance._equipmentImage[slotIndex].sprite = null;

            if (onEquipmentChanged != null)
            {
                onEquipmentChanged.Invoke(null, oldItem);
            }
        }
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.U))
        {
            UnequipAll();
        }
    }

    public void UnequipAll()
    {
        for (int i = 0; i < _currentEquipment.Length; i++)
        {
            Unequip(i);
        }
    }
    

}