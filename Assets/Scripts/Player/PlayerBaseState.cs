using UnityEngine;

public abstract class PlayerBaseState
{
    public abstract void EnterState(PlayerStateManager baseState);

    public abstract void UpdateState(PlayerStateManager baseState);

    public abstract void ExitState(PlayerStateManager baseState);
}
