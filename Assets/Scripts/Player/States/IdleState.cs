using UnityEngine;

public class IdleState : State
{
    public IdleState(PlayerScript player, PlayerStateMachine sm) : base(player, sm)
    {

    }


    public override void Update()
    {
        player.animator.Play("Idle");

        //HandleAnim();
        HandleStates();
    }

    void HandleStates()
    {
        if (player.moveAction.action.IsPressed())
        {
            sm.ChangeState(sm.runState);
        }
        else if (player.jumpAction.IsPressed())
        {
            sm.ChangeState(sm.jumpState);
        }
    }
}
