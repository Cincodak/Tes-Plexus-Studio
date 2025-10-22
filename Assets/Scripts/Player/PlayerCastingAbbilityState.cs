using UnityEngine;

public class PlayerCastingAbbilityState : PlayerBaseState
{
    private float _castingTimer;
    private int _abbilityNumber;
    private AbbilityManager _abbility;

    public override void EnterState(PlayerStateManager baseState)
    {
        UIManager._instance._statePlayer.text = "Casting State";

        _abbilityNumber = baseState._abbilityValue;

        _abbility = baseState._abbilityData[_abbilityNumber - 1]._prefabAbbility.GetComponent<AbbilityManager>();
        _castingTimer = _abbility._abbilityData._castingTimer;
        _abbility._caster = baseState.gameObject;

        baseState._animator.SetTrigger("Casting");
    }

    public override void ExitState(PlayerStateManager baseState)
    {
        baseState._animator.ResetTrigger("Casting");
    }

    public override void UpdateState(PlayerStateManager baseState)
    {
        _castingTimer -= Time.deltaTime;
        if (_castingTimer < 0)
        {
            baseState.SpawnAbbility(_abbilityNumber);
            baseState.ExitState();
            baseState.SwitchState(baseState._moveState);
        }
    }
}
