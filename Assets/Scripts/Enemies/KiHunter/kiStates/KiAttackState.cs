using UnityEngine;

public class KiAttackState : KiHunterState
{
    public KiAttackState(KiHunterScript kiHunter, KiHunterStateMachine sm) : base(kiHunter, sm)
    {

    }

    public override void Update()
    {
        Debug.Log("attacking");

        Vector2 direction = (kiHunter.transform.position - kiHunter.playerReferenceSO.playerPosition.transform.position).normalized;
        kiHunter.rb.linearVelocity = direction * Time.deltaTime * 2;

        Debug.Log(direction);
        if (!AttackPlayer())
        {
           
        }
        CheckForIdle();
    }

    bool AttackPlayer()
    {
        float dist = Vector2.Distance(kiHunter.playerReferenceSO.playerPosition.transform.position, kiHunter.transform.position);

        if (dist < 5)
        {
            kiHunter.animator.Play("Ki-Attack");
            return true;
        }
        else
        {
            kiHunter.animator.Play("Ki-Idle");
            return false;
        }
    }

    void CheckForIdle()
    {
        float dist = Vector2.Distance(kiHunter.playerReferenceSO.playerPosition.transform.position, kiHunter.transform.position);

        if(dist > 15)
        {
            sm.ChangeState(sm.kiIdleState);
        }
    }

}
