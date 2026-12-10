using UnityEngine;

public class KiHunterStateMachine 
{
    public KiHunterState currentState, lastState;

    //declare all states here
    public KiIdleState kiIdleState;
    public KiAttackState kiAttackState;
    //public RunState runState;

    //constructor
    public KiHunterStateMachine(KiHunterScript kiHunter)
    {
        //initialise all states here
        kiIdleState = new KiIdleState(kiHunter, this);
        kiAttackState = new KiAttackState(kiHunter, this);
        //jumpState = new JumpState(kiHunter, this);
        //runState = new RunState(kiHunter, this);

    }

    public void Init(KiHunterState startingState)
    {
        currentState = startingState;
        lastState = null;
        startingState.Enter();
    }

    public void ChangeState(KiHunterState newState)
    {
        currentState.Exit();

        lastState = currentState;
        currentState = newState;
        newState.Enter();
    }

    public void Update()
    {
        currentState.Update();
    }

    public void FixedUpdate()
    {
        currentState.FixedUpdate();
    }
}
