using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int _healthAmount;
    internal void ApplyDamage(int amount)
    {
        _healthAmount -= amount;
        if (_healthAmount > 0) return;
        Destroy(gameObject); 
    }
}
