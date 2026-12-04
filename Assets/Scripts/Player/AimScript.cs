using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.OnScreen;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class AimScript : MonoBehaviour
{
    public InputActionReference aimAction;
    public GameObject aimJoystick;

    public Vector2 aimPoint;
    public Vector2 startPoint;

    //bool validPosition = false;
    public bool aiming = false; //reset after testing
    //int numberOfTouch;
    string aimOutput;

    public float aimAngle = 0f;
    public float missileXVel, missileYVel;

    void Awake()
    {
        EnhancedTouchSupport.Enable();
    }

    public void Start()
    {
       startPoint = aimJoystick.transform.position;
    }

    public void Update()
    {
        aimPoint = aimAction.action.ReadValue<Vector2>();

        if (aimPoint.x > 0.1f || aimPoint.y > 0.1f || aimPoint.x < -0.1f || aimPoint.y < -0.1f)
        {
            aiming = true;
        }
        else
        {
            aiming = false;
        }

        if(aiming)
        {
            CalcAngle();
            HandleOutput();
            MissileCalculations();
        }

        //Debug.Log("Aim Angle; " + aimAngle);
        Debug.Log("Aim Output; " + aimOutput);

    }

    void CalcAngle()
    {
        aimAngle = Vector2.SignedAngle(startPoint, aimPoint);

        if(aimAngle < 0f)
        {
            aimAngle += 360;
        }
    }

    void MissileCalculations()  //Should be moved to a missile Script
    {
        if (HandleOutput() == "Left")
        {
            missileXVel = -10f;
            missileYVel = 0f;
        }
        else if (HandleOutput() == "UpLeft")
        {
            missileXVel = -8f;
            missileYVel = 8f;
        }
        else if (HandleOutput() == "Up")
        {
            missileXVel = 0f;
            missileYVel = 10f;
        }
        else if (HandleOutput() == "UpRight")
        {
            missileXVel = 8f;
            missileYVel = 8f;
        }
        else if (HandleOutput() == "Right")
        {
            missileXVel = 15f;
            missileYVel = 0f;
        }
        else if (HandleOutput() == "DownRight")
        {
            missileXVel = 8f;
            missileYVel = -8f;
        }
        else if (HandleOutput() == "Down")
        {
            missileXVel = 0f;
            missileYVel = -10f;
        }
        else if (HandleOutput() == "DownLeft")
        {
            missileXVel = -8f;
            missileYVel = -8f;
        }
        else
        {
            missileXVel = 0;
            missileYVel = 0f;
        }
    }

    public string HandleOutput()
    {
        if(aimAngle <= 277.5f && aimAngle >= 232.5f)
        {
            aimOutput = "Down";
            //Down
        }
        if (aimAngle < 322.5f && aimAngle > 277.5f)
        {
            aimOutput = "DownRight";
            //DownRight
        }
        if (aimAngle <= 7.5f || aimAngle >= 322.5f)
        {
            aimOutput = "Right";
            //Right
        }
        if (aimAngle < 52.5f && aimAngle > 7.5f)
        {
            aimOutput = "UpRight";
            //UpRight
        }
        if (aimAngle <= 97.5f && aimAngle >= 52.5f)
        {
            aimOutput = "Up";
            //Up
        }
        if (aimAngle < 142.5f && aimAngle > 97.5f)
        {
            aimOutput = "UpLeft";
            //UpLeft
        }
        if (aimAngle <= 187.5f && aimAngle >= 142.5f)
        {
            aimOutput = "Left";
            //Left
        }
        if (aimAngle < 232.5f && aimAngle > 187.5f)
        {
            aimOutput = "DownLeft";
            //DownLeft
        }

        return aimOutput;
    }
}
