using System;
using System.Collections;
using UnityEngine;

public class AbbilityManager : MonoBehaviour
{
    [SerializeField] internal AbbilityData _abbilityData;
    [SerializeField] internal GameObject _caster;
    internal GameObject _target;
    private float _travelTimerData;
    private Vector3 _transformForward;

    void Start()
    {
        _transformForward = _caster.transform.forward;
        _travelTimerData = _abbilityData._travelDistance;
        StartCoroutine(Travel());
    }

    void OnTriggerEnter(Collider other)
    {
        _target = other.gameObject;
        StopAllCoroutines();
        Execute();
        Destroy(gameObject);
    }

    IEnumerator Travel()
    {
        while (_travelTimerData > 0)
        {
            _travelTimerData -= Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, transform.position + _transformForward, Time.deltaTime * _abbilityData._speedTravel);
            if (_travelTimerData < 0)
                Destroy(gameObject);
            yield return null;
        }
    }
    
    private void Execute()
    {
        foreach (var effect in _abbilityData._effects)
        {
            effect.Execute(_caster, _target);
        }
    }
}
