using UnityEngine;

public class PunchingController : MonoBehaviour
{
    private StateMachine stateMachine;
    public IdleState IdleState { get; private set; }
    public PunchState PunchState { get; private set; }

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        AnimationClip punchClip = animator.runtimeAnimatorController.animationClips[0];
        punchClip.wrapMode = WrapMode.Loop;
    }

    private void Start()
    {
        stateMachine = new StateMachine();
        IdleState = new IdleState(this);
        PunchState = new PunchState(this);

        stateMachine.Initialize(IdleState);
    }

    private void Update()
    {
        stateMachine.Update();
    }

    public Animator GetAnimator() => animator;

    public void TriggerPunch()
    {
        stateMachine.ChangeState(PunchState);
    }

    public void TriggerIdle()
    {
        stateMachine.ChangeState(IdleState);
    }
}

public class IdleState : IState
{
    private PunchingController controller;

    public IdleState(PunchingController controller)
    {
        this.controller = controller;
    }

    public void Enter()
    {
        Debug.Log("Entering Idle State");
        controller.GetAnimator()?.SetBool("Idle", true);
        controller.GetAnimator()?.SetBool("Punch", false);
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            controller.TriggerPunch();
        }
    }

    public void Exit() { }
}

public class PunchState : IState
{
    private PunchingController controller;

    public PunchState(PunchingController controller)
    {
        this.controller = controller;
    }

    public void Enter()
    {
        Debug.Log("Entering Punching State");
        controller.GetAnimator()?.SetBool("Punch", true);
        controller.GetAnimator()?.SetBool("Idle", false);
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            controller.TriggerIdle();
        }
    }

    public void Exit() { }
}
