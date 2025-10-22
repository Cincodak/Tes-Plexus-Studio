using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Equipment", menuName = "Item/Equiment")]
public class Equipment : Item
{
    public EquipmentClass _equipmentClass;

    public int _armorModifier;
    public int _damageModifier;

    public override void Use()
    {
        EquipmentManager._instance.Equip(this);
        RemoveFromInventory();
    }
}

public enum EquipmentClass {Head, Chest, Legs, Feet, Weapon, Shield}