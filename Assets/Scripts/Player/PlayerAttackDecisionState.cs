using UnityEngine;

public class PlayerAttackDecisionState : PlayerBaseState
{
    private float _attackValueStartTime;
    private float _attackValueEndTime;

    public override void EnterState(PlayerStateManager baseState)
    {
        //enter decision
        UIManager._instance._statePlayer.text = "Decision Attack State";
        UIManager._instance._decisionSlider.SetActive(true);
        UIManager._instance._decisionAttackTime.value = 0;

        _attackValueStartTime = Time.time;
        baseState._animator.SetTrigger("SwordIdle");
    }

    public override void ExitState(PlayerStateManager baseState)
    {
        UIManager._instance._decisionSlider.SetActive(false);

        _attackValueEndTime = Time.time;
        baseState._animator.ResetTrigger("SwordIdle");

        if (_attackValueEndTime - _attackValueStartTime < 0.5f) baseState.SwitchState(baseState._attackState);
        else baseState.SwitchState(baseState._heavyAttackState);
    }

    public override void UpdateState(PlayerStateManager baseState)
    {
        if (!baseState._attackValue) baseState.ExitState();
        UIManager._instance._decisionAttackTime.value += Time.deltaTime;
    }
}
