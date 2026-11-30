using Unity.VisualScripting;
using UnityEngine;

public class JumpState : State
{

    public JumpState(PlayerScript player, PlayerStateMachine sm) : base(player, sm)
    {

    }

    //bool jumped = false;
    public override void Update()
    {
        HandleJump();
        HandleAnim();

        if (player.moveAction.action.IsPressed())
        {
            sm.ChangeState(sm.runState);
        }
        else
        {
            sm.ChangeState(sm.idleState);
        }
    }

    public void HandleJump()
    {
        if(player.grounded)
        {
            player.rb.linearVelocityY += 10;
            player.grounded = false;
        }
    }

    public void HandleAnim()
    {
        if (player.rb.linearVelocityX > 0)
        {
            player.animator.Play("JumpRight-NoAim");
        }
        else if (player.rb.linearVelocityX < 0)
        {
            player.animator.Play("JumpLeft-NoAim");
        }
    }
}
