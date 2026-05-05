using UnityEngine;

public class PowerupManager : MonoBehaviour
{
    [SerializeField] PowerUpSO powerUpSO;
    PlayerController player;
    SpriteRenderer spriteRenderer;
    float timer;

    void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        timer = powerUpSO.GetTime();
    }
    void Update()
    {
        CountdownTimer();
    }
    void CountdownTimer()
    {
        if (spriteRenderer.enabled == false)
        {   if (timer > 0)
            {
                timer -= Time.deltaTime;
                if (timer <= 0)
                {
                    player.DeactivatePowerup(powerUpSO);
                }
            }
            
        }
    }

    void OnTriggerEnter2D(Collider2D collision) 
    {
        int layerIndex = LayerMask.NameToLayer("Player");

        if (collision.gameObject.layer == layerIndex && spriteRenderer.enabled == true)
        {
           spriteRenderer.enabled = false;
           player.ActivatePowerup(powerUpSO);
           
        }
        
    }
}
