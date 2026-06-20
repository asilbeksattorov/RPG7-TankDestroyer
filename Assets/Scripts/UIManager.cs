using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Canvas (ixtiyoriy)")]
    public Canvas targetCanvas;

    private GameManager gm;

    private TextMeshProUGUI levelText;
    private TextMeshProUGUI timerText;
    private TextMeshProUGUI tankCountText;

    private GameObject winPanel;
    private GameObject gameOverPanel;
    private GameObject missionCompletePanel;

    // Button referenslari — LinkToGameManager da ishlatiladi
    private Button nextLevelButton;
    private Button winRestartButton;
    private Button winExitButton;
    private Button gameOverRestartButton;
    private Button gameOverExitButton;
    private Button restartGameButton;
    private Button missionExitButton;

    private Color militaryGreen = new Color(0.10f, 0.40f, 0.10f, 0.92f);
    private Color militaryRed = new Color(0.50f, 0.05f, 0.05f, 0.92f);
    private Color militaryBlue = new Color(0.05f, 0.10f, 0.45f, 0.92f);
    private Color darkBg = new Color(0.04f, 0.06f, 0.04f, 0.88f);
    private Color borderGreen = new Color(0.20f, 0.80f, 0.20f, 1.00f);
    private Color borderRed = new Color(0.90f, 0.20f, 0.20f, 1.00f);
    private Color borderBlue = new Color(0.20f, 0.40f, 0.90f, 1.00f);
    private Color textGreen = new Color(0.50f, 1.00f, 0.50f, 1.00f);
    private Color textRed = new Color(1.00f, 0.40f, 0.40f, 1.00f);
    private Color textBlue = new Color(0.50f, 0.70f, 1.00f, 1.00f);
    private Color textYellow = new Color(1.00f, 0.90f, 0.20f, 1.00f);
    private Color textWhite = new Color(0.95f, 0.95f, 0.95f, 1.00f);

    void Awake()
    {
        // FIX: Start() o'rniga Awake() da UI quramiz — bu GameManager.Start()
        // dan OLDIN bajarilishi kafolatlanadi, shuning uchun Invoke kerak emas.
        Canvas canvas = ResolveCanvas();
        if (canvas == null) return;

        CheckEventSystem();

        BuildHUD(canvas);
        BuildWinPanel(canvas);
        BuildGameOverPanel(canvas);
        BuildMissionCompletePanel(canvas);
    }

    void Start()
    {
        // FIX: GameManager.Instance faqat Start() ga kelib tayyor bo'ladi
        // (Awake() tartibi kafolatlanmaydi), shuning uchun link qilishni
        // Start() da qilamiz.
        gm = GameManager.Instance;
        LinkToGameManager();
    }

    // ─── Canvas va EventSystem yordamchilar ─────────────────────

    Canvas ResolveCanvas()
    {
        if (targetCanvas != null) return targetCanvas;

        GameObject go = GameObject.Find("Canvas");
        if (go != null)
        {
            Canvas c = go.GetComponent<Canvas>();
            if (c != null) return c;
        }

        Canvas found = FindObjectOfType<Canvas>();
        if (found == null)
            Debug.LogError("[UIManager] Hech qanday Canvas topilmadi! Sahnada kamida bitta Canvas bo'lishi shart.");
        return found;
    }

    void CheckEventSystem()
    {
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            Debug.LogWarning("[UIManager] DIQQAT: Sahnada EventSystem yo'q! " +
                             "Tugmalar ishlamaydi. Hierarchy > o'ng tugma > UI > Event System.");
    }

    // ─── HUD ────────────────────────────────────────────────────

    void BuildHUD(Canvas canvas)
    {
        GameObject levelBox = MakeBox(canvas.transform, "LevelBox",
            new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(10f, -10f), new Vector2(160f, 52f),
            militaryGreen, borderGreen);
        levelText = MakeLabel(levelBox.transform, "LEVEL 1 / 10", 16, textGreen);

        GameObject timerBox = MakeBox(canvas.transform, "TimerBox",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -10f), new Vector2(160f, 52f),
            militaryBlue, borderBlue);
        timerText = MakeLabel(timerBox.transform, "01:00", 22, textBlue);

        GameObject tankBox = MakeBox(canvas.transform, "TankBox",
            new Vector2(1f, 1f), new Vector2(1f, 1f),
            new Vector2(-10f, -10f), new Vector2(160f, 52f),
            militaryRed, borderRed);
        tankCountText = MakeLabel(tankBox.transform, "TANKLAR: 3", 16, textRed);
    }

    // ─── Panellar ───────────────────────────────────────────────

    void BuildWinPanel(Canvas canvas)
    {
        winPanel = MakePanel(canvas.transform, "WinPanel", militaryGreen, borderGreen);
        MakePanelTitle(winPanel.transform, "LEVEL COMPLETE", textYellow, 26);
        MakeDivider(winPanel.transform, borderGreen);
        nextLevelButton = MakePanelButton(winPanel.transform, "NextLevelButton", "NEXT LEVEL", militaryGreen, borderGreen, textGreen);
        winRestartButton = MakePanelButton(winPanel.transform, "WinRestartButton", "RESTART", darkBg, borderGreen, textGreen);
        winExitButton = MakePanelButton(winPanel.transform, "WinExitButton", "EXIT", militaryRed, borderRed, textRed);
        winPanel.SetActive(false);
    }

    void BuildGameOverPanel(Canvas canvas)
    {
        gameOverPanel = MakePanel(canvas.transform, "GameOverPanel", militaryRed, borderRed);
        MakePanelTitle(gameOverPanel.transform, "GAME OVER", textRed, 28);
        MakeSubTitle(gameOverPanel.transform, "Vaqt tugadi. Qayta urining.", textWhite, 14);
        MakeDivider(gameOverPanel.transform, borderRed);
        gameOverRestartButton = MakePanelButton(gameOverPanel.transform, "GameOverRestartButton", "RESTART", militaryRed, borderRed, textWhite);
        gameOverExitButton = MakePanelButton(gameOverPanel.transform, "GameOverExitButton", "EXIT", darkBg, borderRed, textWhite);
        gameOverPanel.SetActive(false);
    }

    void BuildMissionCompletePanel(Canvas canvas)
    {
        missionCompletePanel = MakePanel(canvas.transform, "MissionCompletePanel", militaryBlue, borderBlue);
        MakePanelTitle(missionCompletePanel.transform, "MISSION COMPLETE", textYellow, 26);
        MakeSubTitle(missionCompletePanel.transform, "Congratulations! Siz g'olib bo'ldingiz!", textBlue, 15);
        MakeDivider(missionCompletePanel.transform, borderBlue);
        restartGameButton = MakePanelButton(missionCompletePanel.transform, "RestartGameButton", "RESTART GAME", militaryBlue, borderBlue, textBlue);
        missionExitButton = MakePanelButton(missionCompletePanel.transform, "MissionExitButton", "EXIT", militaryRed, borderRed, textWhite);
        missionCompletePanel.SetActive(false);
    }

    // ─── GameManager ga bog'lash ─────────────────────────────────

    void LinkToGameManager()
    {
        if (gm == null)
        {
            Debug.LogError("[UIManager] GameManager.Instance topilmadi! GameManager sahnada borligini tekshiring.");
            return;
        }

        // Matnlar va panellar
        gm.levelText = levelText;
        gm.timerText = timerText;
        gm.tankCountText = tankCountText;
        gm.winPanel = winPanel;
        gm.gameOverPanel = gameOverPanel;
        gm.missionCompletePanel = missionCompletePanel;

        // FIX: Find() o'rniga to'g'ridan-to'g'ri saqlangan referenslarni beramiz —
        // bu 100% ishonchli va SetActive holati ta'sir qilmaydi.
        gm.nextLevelButton = nextLevelButton;
        gm.winRestartButton = winRestartButton;
        gm.winExitButton = winExitButton;
        gm.gameOverRestartButton = gameOverRestartButton;
        gm.gameOverExitButton = gameOverExitButton;
        gm.restartGameButton = restartGameButton;
        gm.missionExitButton = missionExitButton;

        // Diagnostika
        Debug.Log($"[UIManager] GameManager ga ulandi → " +
                  $"nextLevel={(nextLevelButton ? "OK" : "NULL")}, " +
                  $"winRestart={(winRestartButton ? "OK" : "NULL")}, " +
                  $"winExit={(winExitButton ? "OK" : "NULL")}, " +
                  $"goRestart={(gameOverRestartButton ? "OK" : "NULL")}, " +
                  $"goExit={(gameOverExitButton ? "OK" : "NULL")}, " +
                  $"restart={(restartGameButton ? "OK" : "NULL")}, " +
                  $"missionExit={(missionExitButton ? "OK" : "NULL")}");
    }

    // ─── Yordamchi metodlar ──────────────────────────────────────

    GameObject MakeBox(Transform parent, string name,
        Vector2 anchorMin, Vector2 anchorMax,
        Vector2 pos, Vector2 size, Color bg, Color border)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = anchorMin;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Image img = go.GetComponent<Image>();
        img.color = bg;
        img.raycastTarget = false;
        Outline o = go.AddComponent<Outline>();
        o.effectColor = border;
        o.effectDistance = new Vector2(2, 2);
        return go;
    }

    TextMeshProUGUI MakeLabel(Transform parent, string text, int size, Color color)
    {
        GameObject go = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(8, 4);
        rt.offsetMax = new Vector2(-8, -4);
        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        return tmp;
    }

    GameObject MakePanel(Transform parent, string name, Color bg, Color border)
    {
        GameObject panel = new GameObject(name,
            typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
        panel.transform.SetParent(parent, false);
        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(420, 340);
        Image img = panel.GetComponent<Image>();
        img.color = bg;
        img.raycastTarget = false;
        Outline o = panel.AddComponent<Outline>();
        o.effectColor = border;
        o.effectDistance = new Vector2(2, 2);
        VerticalLayoutGroup vlg = panel.GetComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(24, 24, 24, 24);
        vlg.spacing = 12;
        vlg.childAlignment = TextAnchor.UpperCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true;
        return panel;
    }

    void MakePanelTitle(Transform parent, string text, Color color, int size)
    {
        GameObject go = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 44);
        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
    }

    void MakeSubTitle(Transform parent, string text, Color color, int size)
    {
        GameObject go = new GameObject("SubTitle", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 28);
        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
    }

    void MakeDivider(Transform parent, Color color)
    {
        GameObject go = new GameObject("Divider", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 2);
        Image img = go.GetComponent<Image>();
        img.color = new Color(color.r, color.g, color.b, 0.5f);
        img.raycastTarget = false;
    }

    // FIX: void o'rniga Button qaytaradi — referensni saqlash uchun
    Button MakePanelButton(Transform parent, string name, string label,
        Color bg, Color border, Color textColor)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 48);

        Image img = go.GetComponent<Image>();
        img.color = bg;
        img.raycastTarget = true; // FIX: button click qabul qilishi shart

        Outline o = go.AddComponent<Outline>();
        o.effectColor = border;
        o.effectDistance = new Vector2(1, 1);

        Button btn = go.GetComponent<Button>();
        // FIX: targetGraphic belgilanmasa Unity ba'zan buttonni "ko'rmaydi"
        btn.targetGraphic = img;
        ColorBlock cb = btn.colors;
        cb.normalColor = bg;
        cb.highlightedColor = new Color(border.r, border.g, border.b, 0.5f);
        cb.pressedColor = new Color(border.r * 0.5f, border.g * 0.5f, border.b * 0.5f, 1f);
        cb.selectedColor = bg;
        btn.colors = cb;

        // Matn
        GameObject textGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        textGo.transform.SetParent(go.transform, false);
        RectTransform trt = textGo.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;
        TextMeshProUGUI tmp = textGo.GetComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 16;
        tmp.color = textColor;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false; // text emas, button click qabul qilsin

        return btn; // FIX: referensni qaytaramiz
    }
}
