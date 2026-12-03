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

    bool validPosition = false;
    bool aiming = true; //reset after testing
    int numberOfTouch;

    public float aimAngle = 0f;

    void Awake()
    {
        EnhancedTouchSupport.Enable();
    }

    public void Start()
    {
       startPoint = aimJoystick.transform.position;
    }

    private void OnEnable()
    {
        
    }

    public void Update()
    {

        foreach (var touch in Touch.activeTouches)
        {
            //if (touch.screenPosition.x == aimJoystick.transform.position.x)
            //{
            //    if (!aiming)
            //    {
            //        aiming = true;
            //        break;
            //    }
            //}
        }

        if(aiming)
        {
            CalcAngle();
        }

        /* DISABLE JOYSTICK
         * You find the X and Y locaqtion of where the player touches the screen DONE
         * You move the transform position of the joystick and ENABLE IT
        */

    }

    void CalcAngle()
    {
        aimPoint = aimAction.action.ReadValue<Vector2>();
        aimAngle = Vector2.SignedAngle(startPoint, aimPoint);

        Debug.Log("Aim Angle; " + aimAngle);
    }
}
