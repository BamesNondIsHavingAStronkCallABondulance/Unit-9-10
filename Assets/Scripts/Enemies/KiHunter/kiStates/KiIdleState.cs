using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.UI.Image;

public class KiIdleState : KiHunterState
{
    public KiIdleState(KiHunterScript kiHunter, KiHunterStateMachine sm) : base(kiHunter, sm)
    {

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public override void Update()
    {
        DetectPlayer();
    }

    void DetectPlayer()
    {
        float dist = Vector2.Distance(kiHunter.playerReferenceSO.playerPosition.transform.position, kiHunter.transform.position);

        if(dist < 4)
        {
            sm.ChangeState(sm.kiAttackState);
        }
    }
}
