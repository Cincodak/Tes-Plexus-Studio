using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    #region Singleton
    public static UIManager _instance;

    void Awake()
    {
        _instance = this;
    }
    #endregion

    [SerializeField] internal TextMeshProUGUI _positionPlayer;
    [SerializeField] internal TextMeshProUGUI _statePlayer;

    [SerializeField] private Image[] _panelAbbility;
    [SerializeField] private List<CooldownData> _toCooldownData;

    [SerializeField] internal GameObject _decisionSlider;
    [SerializeField] internal Slider _decisionAttackTime;

    [SerializeField] internal Image[] _equipmentImage;

    void Update()
    {
        if (_toCooldownData.Count == 0) return;

        foreach (var number in _toCooldownData)
        {
            _panelAbbility[number._numberData].fillAmount -= Time.deltaTime * (1 / number._cooldownData);
            if (_panelAbbility[number._numberData].fillAmount <= 0)
            {
                PlayerStateManager._instance._abbilityData[number._numberData]._isCooldown = false;
                _toCooldownData.Remove(number);
            }
        }
    }

    internal void GetCooldownData(int number, AbbilityData data)
    {
        CooldownData cooldownData = new CooldownData();
        cooldownData._numberData = number - 1;
        cooldownData._cooldownData = data._cooldown;

        _panelAbbility[cooldownData._numberData].fillAmount = 1;

        _toCooldownData.Add(cooldownData);
    }
}

[Serializable]
class CooldownData
{
    public int _numberData;
    public float _cooldownData;
}