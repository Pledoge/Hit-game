using UnityEngine;
using System;

public enum PunchSide { Left, Right, None }

public class FighterPunch : MonoBehaviour
{
    private Animator animator;
    private Quaternion initialRotation;
    
    [Header("Combat Stats")]
    public float damageAmount = 10f;
    public float staminaMax = 100f;
    public float staminaCurrent;
    public float staminaCost = 20f;
    public float staminaRegenRate = 20f;
    public float punchDuration = 0.8f; // Longer for the 0.5s check rule

    [Header("State")]
    public bool isPunching = false;
    public PunchSide lastPunchSide = PunchSide.None;
    public float punchStartTime = 0f;
    public bool hasDealtDamage = false;

    private static readonly int HashPunchLeft = Animator.StringToHash("PunchLeft");
    private static readonly int HashPunchRight = Animator.StringToHash("PunchRight");
    private static readonly int HashHit = Animator.StringToHash("Hit");
    private static readonly int HashIdle = Animator.StringToHash("Idle");

    public event Action<FighterPunch, PunchSide, float> OnPunchInitiated;
    
    private float punchTimer = 0f;

    public bool isExhausted => staminaCurrent < staminaCost;
    public string fighterName = "Fighter";

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (animator != null) animator.applyRootMotion = false; // Disable root motion to prevent unintended movement/rotation
        initialRotation = transform.rotation;
        staminaCurrent = staminaMax;
    }

    void LateUpdate()
    {
        // Force initial rotation every frame to prevent root motion from turning the character
        transform.rotation = initialRotation;
    }

    void Update()
    {
        RegenStamina();

        if (isPunching)
        {
            punchTimer += Time.deltaTime;
            if (punchTimer >= punchDuration)
            {
                StopPunch();
            }
        }
    }

    private void RegenStamina()
    {
        if (!isPunching && staminaCurrent < staminaMax)
        {
            staminaCurrent += staminaRegenRate * Time.deltaTime;
            staminaCurrent = Mathf.Min(staminaCurrent, staminaMax);
        }
    }

    public void StartPunch(PunchSide side)
    {
        if (isPunching || isExhausted || animator == null) return;

        staminaCurrent -= staminaCost;
        lastPunchSide = side;
        punchStartTime = Time.time;
        isPunching = true;
        punchTimer = 0f;
        hasDealtDamage = false;

        animator.SetTrigger(side == PunchSide.Left ? HashPunchLeft : HashPunchRight);
        
        // Notify GameManager to schedule a check in 0.5s
        OnPunchInitiated?.Invoke(this, side, punchStartTime);
    }

    public void InterruptAndHit()
    {
        if (animator != null)
        {
            animator.SetTrigger(HashHit);
        }
        ResetToIdle();
    }

    public void ResetToIdle()
    {
        isPunching = false;
        punchTimer = 0f;
        hasDealtDamage = false;
        lastPunchSide = PunchSide.None;
        // Optionally force animator back
    }

    private void StopPunch()
    {
        isPunching = false;
        punchTimer = 0f;
        hasDealtDamage = false;
        lastPunchSide = PunchSide.None;
    }
}
