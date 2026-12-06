using UnityEngine;
using static UnityEngine.UI.Image;

public class KiIdleState : KiHunterState
{
    public KiIdleState(KiHunterScript kiHunter, KiHunterStateMachine sm) : base(kiHunter, sm)
    {

    }

    public Vector3 origin, direction;
    float maxDist;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public override void Update()
    {
        
    }

    void DetectPlayer()
    {
        //Physics2D.Raycast(kiHunter.transform.position, kiHunter.playerInfoSO.)
    }
}
