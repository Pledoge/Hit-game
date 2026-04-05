using UnityEngine;
using System;

public class FighterHealth : MonoBehaviour
{
    public HealthBarUI healthBar;
    public HealthBarUI staminaBar; // Added for Stamina optimization
    
    public float maxHealth = 100f;
    public float currentHealth;
    public string fighterName;

    private FighterPunch puncher;

    public event Action OnDamaged;
    public event Action OnDeath;

    void Awake()
    {
        puncher = GetComponent<FighterPunch>();
    }

    void Start()
    {
        currentHealth = maxHealth;
        // Initialization is now managed by GameManager to ensure UI alignment
    }

    public void InitializeBars(bool isRTL)
    {
        if (healthBar != null) healthBar.Initialize(maxHealth, isRTL);
        if (staminaBar != null && puncher != null) staminaBar.Initialize(puncher.staminaMax, isRTL);
    }

    void Update()
    {
        // Sync stamina bar every frame (smoothly)
        if (staminaBar != null && puncher != null)
        {
            staminaBar.SetHealth(puncher.staminaCurrent);
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);
        
        if (healthBar != null) healthBar.SetHealth(currentHealth);
        
        // Trigger visual/animation feedback
        if (puncher != null) puncher.InterruptAndHit();
        OnDamaged?.Invoke();

        if (currentHealth <= 0)
        {
            OnDeath?.Invoke();
        }
    }

    public bool IsDead() => currentHealth <= 0;
}
