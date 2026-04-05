using UnityEngine;

public class Fighter1Controller : MonoBehaviour
{
    private FighterPunch punchComponent;

    void Awake()
    {
        Initialize();
    }

    public void Initialize()
    {
        if (punchComponent == null)
        {
            punchComponent = GetComponent<FighterPunch>();
            if (punchComponent != null) punchComponent.fighterName = "Fighter1";
        }
    }

    void Update()
    {
        // Only allow punch if Game is Playing (handled in GameManager check)
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;
        if (GameManager.Instance != null && !GameManager.Instance.IsGameStarted) return;

        if (Input.GetKeyDown(KeyCode.A))
        {
            if (punchComponent != null) punchComponent.StartPunch(PunchSide.Left);
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            if (punchComponent != null) punchComponent.StartPunch(PunchSide.Right);
        }
    }
}
