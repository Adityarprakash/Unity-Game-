using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float torqueAmount = 1f;
    [SerializeField] float baseSpeed = 15f;
    [SerializeField] float boostSpeed = 30f;
    [SerializeField] ParticleSystem powerupParticles;
    [SerializeField] ScoreManager scoreManager;

    InputAction moveAction;
    Rigidbody2D myRigidbody2D;
    SurfaceEffector2D surfaceEffector2D;
    
    
    Vector2 moveVector;
    bool canControlPlayer = true;
    float previousRotation;
    float totalRotation;
    int activePowerupCount;
    
    
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        myRigidbody2D = GetComponent<Rigidbody2D>();
        surfaceEffector2D = FindFirstObjectByType<SurfaceEffector2D>();
        
    }

    void Update()
    { if (canControlPlayer)
        {
            RotatePlayer();
            BoostPlayer();
            calculateFlips();
        }
          
    
    }
    void RotatePlayer()
    {
         
        moveVector = moveAction.ReadValue<Vector2>();
        if (moveVector.x <0)
        {
            myRigidbody2D.AddTorque(torqueAmount);
        }
        else if (moveVector.x > 0)
        {
            myRigidbody2D.AddTorque(-torqueAmount);
        }
    }
    void BoostPlayer()
    {
        if (moveVector.y > 0)
        {
            surfaceEffector2D.speed = boostSpeed;
        }
        else
        {
            surfaceEffector2D.speed = baseSpeed;
        }
    }

    void calculateFlips()
    {
        float currentRotation = transform.rotation.eulerAngles.z;
        totalRotation += Mathf.DeltaAngle(previousRotation, currentRotation);
        if (totalRotation > 340 || totalRotation < -340)
        {
        
            totalRotation = 0;
            scoreManager.AddScore(100);
        }
        
        previousRotation = currentRotation;
    }
    public void DisableControl()
    {
        canControlPlayer = false;
    }
    public void ActivatePowerup(PowerUpSO powerup)
    {
        powerupParticles.Play();
        activePowerupCount++;

        if (powerup.GetPowerupType() == "Speed")
        {
            baseSpeed += powerup.GetValueChange();
            boostSpeed += powerup.GetValueChange();
        }
        else if (powerup.GetPowerupType() == "Torque")
        {
            torqueAmount += powerup.GetValueChange();
        }
    }
    public void DeactivatePowerup(PowerUpSO powerup)
    {
        activePowerupCount--;
        if (activePowerupCount <= 0)
        {
            powerupParticles.Stop();
        }
        if (powerup.GetPowerupType() == "Speed")
        {
            baseSpeed -= powerup.GetValueChange();
            boostSpeed -= powerup.GetValueChange();
        }
        else if (powerup.GetPowerupType() == "Torque")
        {
            torqueAmount -= powerup.GetValueChange();
        }
    }
}
