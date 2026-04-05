using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Fighters")]
    public GameObject fighter1;
    public GameObject fighter2;

    [Header("Game State")]
    public bool IsGameStarted = false;
    public bool IsGameOver = false;

    private FighterPunch f1Punch;
    private FighterPunch f2Punch;
    private FighterHealth f1Health;
    private FighterHealth f2Health;

    private GameObject startUI;
    private GameObject endUI;
    private Text endText;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (GetComponent<EffectManager>() == null) gameObject.AddComponent<EffectManager>();
        
        EnsureEventSystem();
        InitializeFighters();
        CreateGameUI(); 
        
        Time.timeScale = 0; 
    }

    void EnsureEventSystem()
    {
        if (EventSystem.current == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
    }

    void InitializeFighters()
    {
        fighter1 = GameObject.Find("Fighter1_Manual");
        fighter2 = GameObject.Find("Fighter2_Manual");

        if (fighter1 != null) { 
            f1Punch = fighter1.GetComponent<FighterPunch>(); 
            f1Health = fighter1.GetComponent<FighterHealth>();
            f1Punch.OnPunchInitiated += OnFighterPunchStarted;
        }
        if (fighter2 != null) { 
            f2Punch = fighter2.GetComponent<FighterPunch>(); 
            f2Health = fighter2.GetComponent<FighterHealth>(); 
            f2Punch.OnPunchInitiated += OnFighterPunchStarted;
        }
    }

    void OnFighterPunchStarted(FighterPunch attacker, PunchSide side, float startTime)
    {
        // Schedule damage check in 0.5s
        StartCoroutine(ScheduledDamageCheck(attacker, side, startTime));
    }

    IEnumerator ScheduledDamageCheck(FighterPunch attacker, PunchSide side, float startTime)
    {
        yield return new WaitForSeconds(0.5f);

        if (IsGameOver || !IsGameStarted) yield break;
        // If attacker was interrupted/hit before this, their punch fails
        if (!attacker.isPunching) yield break;

        FighterPunch defender = (attacker == f1Punch) ? f2Punch : f1Punch;
        FighterHealth defenderHealth = (attacker == f1Punch) ? f2Health : f1Health;
        FighterHealth attackerHealth = (attacker == f1Punch) ? f1Health : f2Health;

        // Condition 1: Defender must be in a Punching state to be "vulnerable" (Idle is blocking/safe)
        if (!defender.isPunching) yield break;

        // Lanes: Red.Left vs Blue.Right | Red.Right vs Blue.Left
        bool sameLane = (attacker.lastPunchSide != defender.lastPunchSide);

        if (sameLane)
        {
            // CLASH: Only the EARLIER one deals damage.
            // If the current attacker is LATER, it takes damage from the defender's check (which will happen at its own 0.5s mark)
            // or we can resolve it now.
            if (attacker.punchStartTime < defender.punchStartTime)
            {
                // Attacker was faster!
                ApplyCombatResult(defender, defenderHealth, attacker.damageAmount, "Counter Hit!");
            }
            // If attacker is later, we do nothing here; the defender's coroutine will handle the hit.
        }
        else
        {
            // TRADE: Different lanes, both land hits.
            ApplyCombatResult(defender, defenderHealth, attacker.damageAmount, "Trade Hit!");
        }
    }

        void ApplyCombatResult(FighterPunch victimPunch, FighterHealth victimHealth, float damage, string log)
    {
        Debug.Log($"COMBAT: {victimHealth.fighterName} hit! {log}");
        victimHealth.TakeDamage(damage);

        if (CameraFollow.Instance != null)
 CameraFollow.Instance.Shake(0.15f, 0.2f);
        if (EffectManager.Instance != null)
        {
            Vector3 hitPos = (fighter1.transform.position + fighter2.transform.position) / 2f + Vector3.up * 1.2f;
            EffectManager.Instance.CreateHitEffect(hitPos, victimHealth.fighterName.Contains("Red") ? Color.red : Color.blue);
        }
    }

    void Update()
    {
        if (!IsGameStarted || IsGameOver) return;
        CheckGameOver();
    }

    void CheckGameOver()
    {
        if (f1Health != null && f1Health.IsDead()) EndGame();
        else if (f2Health != null && f2Health.IsDead()) EndGame();
    }

    public void StartGame()
    {
        IsGameStarted = true;
        IsGameOver = false;
        if (startUI != null) startUI.SetActive(false);
        Time.timeScale = 1;
    }

    void EndGame()
    {
        IsGameOver = true;
        Time.timeScale = 0.0001f; // Slow down instead of 0 to keep UI responsive if needed, though buttons work at 0
        if (endUI != null) endUI.SetActive(true);
        string winner = (f1Health != null && f1Health.IsDead()) ? "Blue Fighter (AI) Wins!" : "Red Fighter (You) Wins!";
        if (endText != null) endText.text = winner;
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void CreateGameUI()
    {
        GameObject canvasObj = GameObject.Find("HealthCanvas");
        if (canvasObj == null) canvasObj = new GameObject("HealthCanvas");
        
        Canvas canvas = canvasObj.GetComponent<Canvas>();
        if (canvas == null) canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        if (canvasObj.GetComponent<GraphicRaycaster>() == null) canvasObj.AddComponent<GraphicRaycaster>();

        // Cleanup
        for (int i = canvasObj.transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(canvasObj.transform.GetChild(i).gameObject);

        Transform root = canvasObj.transform;

        // Health Bars
        var redBars = CreateStatBars(root, "Red", true, Color.red); 
        if (f1Health != null) { f1Health.healthBar = redBars.hp; f1Health.staminaBar = redBars.sp; f1Health.InitializeBars(false); }
        var blueBars = CreateStatBars(root, "Blue", false, Color.blue);
        if (f2Health != null) { f2Health.healthBar = blueBars.hp; f2Health.staminaBar = blueBars.sp; f2Health.InitializeBars(true); }

        CreateTouchControls(root);
        SetupCommonUI(root);
    }

    struct StatResult { public HealthBarUI hp; public HealthBarUI sp; }
    StatResult CreateStatBars(Transform parent, string name, bool isLeft, Color color)
    {
        GameObject group = new GameObject(name + "_Group");
        group.transform.SetParent(parent);
        RectTransform rt = group.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(isLeft ? 0 : 1, 1);
        rt.anchoredPosition = new Vector2(isLeft ? 50 : -50, -50);
        rt.sizeDelta = new Vector2(450, 80);

        var hp = CreateBar(group.transform, name + "_HP", Vector2.zero, color, 40, !isLeft);
        var sp = CreateBar(group.transform, name + "_SP", new Vector2(0, -50), new Color(0, 0.8f, 0.8f), 20, !isLeft);
        return new StatResult { hp = hp, sp = sp };
    }

    HealthBarUI CreateBar(Transform parent, string name, Vector2 pos, Color color, float h, bool isRTL)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(450, h);
        rt.anchoredPosition = pos;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);

        Slider s = obj.AddComponent<Slider>();
        GameObject bg = new GameObject("BG"); bg.transform.SetParent(obj.transform);
        bg.AddComponent<RectTransform>().anchorMin = Vector2.zero; bg.GetComponent<RectTransform>().anchorMax = Vector2.one; bg.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
        bg.AddComponent<Image>().color = new Color(0.15f, 0.15f, 0.15f, 0.9f);

        GameObject fa = new GameObject("FA"); fa.transform.SetParent(obj.transform);
        fa.AddComponent<RectTransform>().anchorMin = Vector2.zero; fa.GetComponent<RectTransform>().anchorMax = Vector2.one; fa.GetComponent<RectTransform>().offsetMin = new Vector2(4,4); fa.GetComponent<RectTransform>().offsetMax = new Vector2(-4,-4);

        GameObject fill = new GameObject("Fill"); fill.transform.SetParent(fa.transform);
        RectTransform fRect = fill.AddComponent<RectTransform>(); fRect.offsetMin = fRect.offsetMax = Vector2.zero;
        Image fImg = fill.AddComponent<Image>(); fImg.color = color;
        s.fillRect = fRect;

        HealthBarUI ui = obj.AddComponent<HealthBarUI>();
        ui.Initialize(100f, isRTL);
        return ui;
    }

    void CreateTouchControls(Transform parent)
    {
        CreateTouchBtn(parent, "TouchL", new Vector2(0,0), new Vector2(0.5f, 1), () => { if(f1Punch) f1Punch.StartPunch(PunchSide.Left); });
        CreateTouchBtn(parent, "TouchR", new Vector2(0.5f,0), new Vector2(1, 1), () => { if(f1Punch) f1Punch.StartPunch(PunchSide.Right); });
    }

    void CreateTouchBtn(Transform parent, string name, Vector2 min, Vector2 max, UnityEngine.Events.UnityAction action)
    {
        GameObject b = new GameObject(name); b.transform.SetParent(parent);
        b.transform.SetAsFirstSibling();
        RectTransform rt = b.AddComponent<RectTransform>(); rt.anchorMin = min; rt.anchorMax = max; rt.offsetMin = rt.offsetMax = Vector2.zero;
        Image img = b.AddComponent<Image>(); img.color = Color.clear; img.raycastTarget = true;
        b.AddComponent<Button>().onClick.AddListener(action);
    }

    void SetupCommonUI(Transform root)
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        // START UI
        startUI = new GameObject("StartUI"); startUI.transform.SetParent(root);
        RectTransform sr = startUI.AddComponent<RectTransform>(); sr.anchorMin = Vector2.zero; sr.anchorMax = Vector2.one; sr.offsetMin = sr.offsetMax = Vector2.zero;
        startUI.AddComponent<Image>().color = new Color(0,0,0,0.95f); startUI.GetComponent<Image>().raycastTarget = true;

        GameObject r = new GameObject("Rules"); r.transform.SetParent(startUI.transform);
        Text t = r.AddComponent<Text>(); t.font = font; t.fontSize = 32; t.color = Color.white; t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
        t.text = "BOXING MASTER\n\nRED is YOU (Left)\nBLUE is AI (Right)\n\nRules:\n1. Check at 0.5s: ONLY hit while opponent attacks!\n2. Same lane: Faster puncher counters.\n3. Different lane: Trade hits.\n4. Hit resets opponent to Idle.\n\nReady?";
        RectTransform rr = r.GetComponent<RectTransform>(); rr.anchorMin = rr.anchorMax = new Vector2(0.5f, 0.6f); rr.sizeDelta = new Vector2(900, 500); rr.anchoredPosition = Vector2.zero;

        GameObject b = new GameObject("StartBtn"); b.transform.SetParent(startUI.transform);
        b.AddComponent<Button>().onClick.AddListener(StartGame);
        b.AddComponent<Image>().color = Color.green;
        RectTransform br = b.GetComponent<RectTransform>(); br.anchorMin = br.anchorMax = new Vector2(0.5f, 0.25f); br.sizeDelta = new Vector2(300, 100); br.anchoredPosition = Vector2.zero;
        GameObject bt = new GameObject("Text"); bt.transform.SetParent(b.transform);
        Text btt = bt.AddComponent<Text>(); btt.font = font; btt.text = "FIGHT!"; btt.fontSize = 36; btt.color = Color.white; btt.alignment = TextAnchor.MiddleCenter; btt.raycastTarget = false;
        RectTransform btr = bt.GetComponent<RectTransform>(); btr.anchorMin = Vector2.zero; btr.anchorMax = Vector2.one; btr.offsetMin = btr.offsetMax = Vector2.zero;

        // END UI
        endUI = new GameObject("EndUI"); endUI.transform.SetParent(root);
        RectTransform er = endUI.AddComponent<RectTransform>(); er.anchorMin = Vector2.zero; er.anchorMax = Vector2.one; er.offsetMin = er.offsetMax = Vector2.zero;
        endUI.AddComponent<Image>().color = new Color(0,0,0,0.85f); endUI.GetComponent<Image>().raycastTarget = true;

        GameObject w = new GameObject("Winner"); w.transform.SetParent(endUI.transform);
        endText = w.AddComponent<Text>(); endText.font = font; endText.fontSize = 50; endText.color = Color.yellow; endText.alignment = TextAnchor.MiddleCenter; endText.raycastTarget = false;
        RectTransform wr = w.GetComponent<RectTransform>(); wr.anchorMin = wr.anchorMax = new Vector2(0.5f, 0.6f); wr.sizeDelta = new Vector2(800, 200); wr.anchoredPosition = Vector2.zero;

        GameObject rb = new GameObject("ReBtn"); rb.transform.SetParent(endUI.transform);
        rb.AddComponent<Button>().onClick.AddListener(RestartGame);
        rb.AddComponent<Image>().color = Color.white;
        RectTransform rbr = rb.GetComponent<RectTransform>(); rbr.anchorMin = rbr.anchorMax = new Vector2(0.5f, 0.35f); rbr.sizeDelta = new Vector2(300, 80); rbr.anchoredPosition = Vector2.zero;
        GameObject rt = new GameObject("Text"); rt.transform.SetParent(rb.transform);
        Text rtt = rt.AddComponent<Text>(); rtt.font = font; rtt.text = "RESTART"; rtt.fontSize = 28; rtt.color = Color.black; rtt.alignment = TextAnchor.MiddleCenter; rtt.raycastTarget = false;
        RectTransform rtr = rt.GetComponent<RectTransform>(); rtr.anchorMin = Vector2.zero; rtr.anchorMax = Vector2.one; rtr.offsetMin = rtr.offsetMax = Vector2.zero;

        endUI.SetActive(false);
        startUI.transform.SetAsLastSibling();
    }
}
