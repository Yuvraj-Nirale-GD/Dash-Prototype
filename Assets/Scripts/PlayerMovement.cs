using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private InputSystem_Actions  Input;
    public static PlayerMovement Instance {get; private set;}
    private float ButtonInterval = 2f;
    public float timer;
    public float SlideTimer;

    private bool TimerStart = false; 
    
    private void Awake()
    {
        Input = new InputSystem_Actions();
        Input.Player.Enable();

        if(Instance == null){
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else 
        {
            Destroy(gameObject);
        }
        timer = ButtonInterval;
        SlideTimer = ButtonInterval;
    }
    void Update()
    {
        if (TimerStart)
        { 
            timer -= Time.deltaTime;
            SlideTimer += Time.deltaTime;
            if (timer <= 0f)
            {
                TimerStart = false;
                timer = ButtonInterval;
            }
        }

    }

    public Vector2 GetMovement(){
        Vector2 InputVector = Input.Player.Move.ReadValue<Vector2>();
        return InputVector.normalized;
    }
    public bool OnDash()
    {
        if(Input.Player.Dash.WasPressedThisFrame() && !TimerStart)
        {
            TimerStart = true;
            SlideTimer = 0f;
            return true;
        }
        if( Input.Player.Dash.WasReleasedThisFrame())
        {
            return false;
        }
        return false;
    }
    void OnDisable(){
        Input.Player.Disable();
        Input.Dispose();
    }
    
    
}
