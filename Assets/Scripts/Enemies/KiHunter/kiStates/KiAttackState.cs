using UnityEngine;

public class KiAttackState : KiHunterState
{
    public KiAttackState(KiHunterScript kiHunter, KiHunterStateMachine sm) : base(kiHunter, sm)
    {

    }

    public override void Update()
    {
        Debug.Log("attacking");
    }

}
