using UnityEngine;

public class KiAttackState : KiHunterState
{
    public KiAttackState(KiHunterScript kiHunter, KiHunterStateMachine sm) : base(kiHunter, sm)
    {

    }

    float attackTimer = 0;

    public override void Update()
    {
        Vector2 direction = (kiHunter.playerReferenceSO.playerPosition.transform.position - kiHunter.transform.position).normalized;

        if (!AttackPlayer())
        {
            kiHunter.rb.linearVelocity = direction * 3;
        }
        else
        {
            if (attackTimer <= 0)
            {
                kiHunter.InstantiateAcid();
                attackTimer = 1.5f;
            }
            else
            {
                attackTimer -= Time.deltaTime;
            }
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
