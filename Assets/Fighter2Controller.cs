using UnityEngine;
using System.Collections.Generic;

public class Fighter2Controller : MonoBehaviour
{
    private FighterPunch punchComponent;
    private float nextPunchTime = 0f;
    
    // Adaptive AI: remembers player's favorite lanes
    private List<PunchSide> playerHistory = new List<PunchSide>();
    private const int HistoryLimit = 5;

    void Awake()
    {
        Initialize();
    }

    public void Initialize()
    {
        if (punchComponent == null)
        {
            punchComponent = GetComponent<FighterPunch>();
            if (punchComponent != null) punchComponent.fighterName = "Fighter2";
        }
        nextPunchTime = Time.time + Random.Range(1.5f, 3.5f);
    }

    void Start()
    {
        // Subscribe to player's punches if possible
        var f1 = GameObject.Find("Fighter1_Manual");
        if (f1 != null)
        {
            var p1 = f1.GetComponent<FighterPunch>();
            if (p1 != null) p1.OnPunchInitiated += (p, side, time) => RecordPlayerMove(side, time);
        }
    }

    void RecordPlayerMove(PunchSide side, float time)
    {
        playerHistory.Add(side);
        if (playerHistory.Count > HistoryLimit) playerHistory.RemoveAt(0);
    }

    void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.IsGameOver || !GameManager.Instance.IsGameStarted) return;

        if (Time.time >= nextPunchTime && punchComponent != null && !punchComponent.isPunching)
        {
            PunchSide targetSide = Decideside();
            punchComponent.StartPunch(targetSide);
            
            // Randomize next interval
            nextPunchTime = Time.time + Random.Range(1f, 2.5f);
        }
    }

    PunchSide Decideside()
    {
        // Simple adaptive logic:
        // If player uses Left a lot, AI tries to counter with Right (Same Lane Clash)
        // or matches Left (Trade). Let's go for Clash Countering.
        
        if (playerHistory.Count < 2) return Random.value > 0.5f ? PunchSide.Left : PunchSide.Right;

        int leftCount = 0;
        foreach(var s in playerHistory) if (s == PunchSide.Left) leftCount++;

        float leftProb = (float)leftCount / playerHistory.Count;
        
        // If player likes Left, AI counters with Right (Lane Clash)
        if (Random.value < leftProb) return PunchSide.Right; 
        return PunchSide.Left;
    }
}
