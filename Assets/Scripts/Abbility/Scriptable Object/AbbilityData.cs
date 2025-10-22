using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Abbility Name", menuName = "Abbility/Custom Abbility")]
class AbbilityData : ScriptableObject
{
    public string _label;
    public float _cooldown;
    public float _castingTimer;
    public float _travelDistance;
    public float _speedTravel;
    [SerializeReference] public List<AbbilityEffect> _effects;

    void OnEnable()
    {
        if (string.IsNullOrEmpty(_label)) _label = name;
        if (_effects == null) _effects = new List<AbbilityEffect>();
    }
}

[Serializable]
public abstract class AbbilityEffect
{
    public abstract void Execute(GameObject caster, GameObject target);
}

[Serializable]
class DamageEffect : AbbilityEffect
{
    public int _amount;

    public override void Execute(GameObject caster, GameObject target)
    {
        target.GetComponent<Health>().ApplyDamage(_amount);
        Debug.Log($"{caster.name} dealt {_amount} damage to {target.name}");
    }
}

[Serializable]
class KnockBackEffect : AbbilityEffect
{
    public float _force;

    public override void Execute(GameObject caster, GameObject target)
    {
        var dir = (target.transform.position - caster.transform.position).normalized;
        target.GetComponent<Rigidbody>().AddForce(dir * _force, ForceMode.Impulse);
        Debug.Log($"{caster.name} knocked back {target.name} with force {_force}");
    }
}