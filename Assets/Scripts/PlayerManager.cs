using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private Rigidbody2D playerRB;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float acceleration = 10f;
    [SerializeField] private float DashSpeed = 10f; 
    [SerializeField] private float DashInterval = 0.2f;
    
    private float DashTimer;
    private bool IsDashOn;
    [SerializeField] float CurrentSpeed;
    float currentAcceleration;

    public Vector2 inputVector{get; private set;}
   
    void Start()
    {
        CurrentSpeed = speed;
        currentAcceleration = acceleration;
    }

    void Update()
    {
       if(PlayerMovement.Instance != null )
       {
        inputVector = PlayerMovement.Instance.GetMovement();
        if(PlayerMovement.Instance.OnDash())
        {
            IsDashOn = true;
            CurrentSpeed += DashSpeed;
            currentAcceleration += DashSpeed;
            DashTimer = DashInterval;
        }
        if(IsDashOn)
        {
            DashTimer -= Time.deltaTime;
            if(DashTimer <= 0 )
            {
                IsDashOn = false;
                CurrentSpeed = speed;
                currentAcceleration = acceleration;
            }
            
        }        
       }
    }
    void FixedUpdate(){
        Vector2 Target = inputVector*CurrentSpeed;
        
        playerRB.linearVelocity = Vector2.MoveTowards(playerRB.linearVelocity,
        Target, 
        currentAcceleration*Time.fixedDeltaTime);
        

    }
}
