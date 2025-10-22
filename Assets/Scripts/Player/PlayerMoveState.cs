using UnityEngine;

public class PlayerMoveState : PlayerBaseState
{
    float _turnSmoothVelocity;
    
    public override void EnterState(PlayerStateManager baseState)
    {
        baseState._animator.SetTrigger("Idle");

        UIManager._instance._statePlayer.text = "Move State";
    }

    public override void ExitState(PlayerStateManager baseState)
    {
        baseState._animator.ResetTrigger("Idle");
        baseState._animator.ResetTrigger("Walking");
    }

    public override void UpdateState(PlayerStateManager baseState)
    {
        Vector3 input = new Vector3(baseState._moveValue.x, 0, baseState._moveValue.y);
        
        if (baseState._moveValue == Vector2.zero)
        {
            baseState._animator.SetTrigger("Idle");
            baseState._animator.ResetTrigger("Walking");
        }
        else
        {
            baseState._animator.SetTrigger("Walking");
            baseState._animator.ResetTrigger("Idle");

            float targetAngle = Mathf.Atan2(input.x, input.z) * Mathf.Rad2Deg + baseState._camera.transform.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(baseState.transform.eulerAngles.y, targetAngle, ref _turnSmoothVelocity, baseState._rotationSpeed);

            baseState.transform.rotation = Quaternion.Euler(0, angle, 0);

            Vector3 moveDir = Quaternion.Euler(0, targetAngle, 0) * Vector3.forward;
            baseState._characterController.Move(moveDir.normalized * Time.deltaTime * baseState._speedMovement);
        }

        if (baseState._attackValue)
        {
            baseState.ExitState();
            baseState.SwitchState(baseState._attackDecisionState);
        }
        if (baseState._abbilityValue != -1 && !baseState._abbilityData[baseState._abbilityValue - 1]._isCooldown)
        {
            baseState.ExitState();
            baseState.SwitchState(baseState._castingAbbilityState);
        }
    }
}