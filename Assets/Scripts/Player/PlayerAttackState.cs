using UnityEngine;

public class PlayerAttackState : PlayerBaseState
{
    float _timeState;
    public override void EnterState(PlayerStateManager baseState)
    {
        UIManager._instance._statePlayer.text = "Normal Attack";
        _timeState = 1;
        baseState._animator.SetTrigger("NormalAttack");
    }

    public override void ExitState(PlayerStateManager baseState)
    {
        baseState._animator.ResetTrigger("NormalAttack");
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
