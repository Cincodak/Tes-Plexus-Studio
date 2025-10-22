using UnityEngine;

public class PlayerHeavyAttackState : PlayerBaseState
{
    float _timeState;
    public override void EnterState(PlayerStateManager baseState)
    {
        UIManager._instance._statePlayer.text = "Heavy Attack";
        _timeState = 1;
        baseState._animator.SetTrigger("HeavyAttack");
    }

    public override void ExitState(PlayerStateManager baseState)
    {
        baseState._animator.ResetTrigger("HeavyAttack");
    }

    public override void UpdateState(PlayerStateManager baseState)
    {
        _timeState -= Time.deltaTime;
        if (_timeState < 0)
        {
            baseState.ExitState();
            baseState.SwitchState(baseState._moveState);
        }
    }
}