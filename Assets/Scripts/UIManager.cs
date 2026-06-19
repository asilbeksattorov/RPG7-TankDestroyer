using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    // GameManager avtomatik topadi
    private GameManager gm;

    // HUD
    private TextMeshProUGUI levelText;
    private TextMeshProUGUI timerText;
    private TextMeshProUGUI tankCountText;

    // Panellar
    private GameObject winPanel;
    private GameObject gameOverPanel;
    private GameObject missionCompletePanel;

    // Ranglar
    private Color militaryGreen = new Color(0.1f, 0.4f, 0.1f, 0.92f);
    private Color militaryRed = new Color(0.5f, 0.05f, 0.05f, 0.92f);
    private Color militaryBlue = new Color(0.05f, 0.1f, 0.45f, 0.92f);
    private Color darkBg = new Color(0.04f, 0.06f, 0.04f, 0.88f);
    private Color borderGreen = new Color(0.2f, 0.8f, 0.2f, 1f);
    private Color borderRed = new Color(0.9f, 0.2f, 0.2f, 1f);
    private Color borderBlue = new Color(0.2f, 0.4f, 0.9f, 1f);
    private Color textGreen = new Color(0.5f, 1f, 0.5f, 1f);
    private Color textRed = new Color(1f, 0.4f, 0.4f, 1f);
    private Color textBlue = new Color(0.5f, 0.7f, 1f, 1f);
    private Color textYellow = new Color(1f, 0.9f, 0.2f, 1f);
    private Color textWhite = new Color(0.95f, 0.95f, 0.95f, 1f);

    void Start()
    {
        gm = GameManager.Instance;
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;

        BuildHUD(canvas);
        BuildWinPanel(canvas);
        BuildGameOverPanel(canvas);
        BuildMissionCompletePanel(canvas);
        LinkToGameManager();
    }

    // ─────────────────────────────────────────
    // HUD
    // ─────────────────────────────────────────
    void BuildHUD(Canvas canvas)
    {
        // LEVEL — yuqori chap
        GameObject levelBox = MakeBox(canvas.transform, "LevelText",
            new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(10, -10), new Vector2(160, 52),
            militaryGreen, borderGreen);
        levelText = MakeLabel(levelBox.transform, "LEVEL  1 / 10", 18, textGreen, true);
        MakeSmallLabel(levelBox.transform, "LEVEL", 10, textGreen);

        // TIMER — yuqori o'rta
        GameObject timerBox = MakeBox(canvas.transform, "TimerText",
            new Vector2(0.5f, 1), new Vector2(0.5f, 1),
            new Vector2(0, -10), new Vector2(160, 52),
            militaryBlue, borderBlue);
        timerText = MakeLabel(timerBox.transform, "01:00", 22, textBlue, true);
        MakeSmallLabel(timerBox.transform, "VAQT", 10, textBlue);

        // TANKLAR — yuqori o'ng
        GameObject tankBox = MakeBox(canvas.transform, "TankCountText",
            new Vector2(1, 1), new Vector2(1, 1),
            new Vector2(-10, -10), new Vector2(160, 52),
            militaryRed, borderRed);
        tankCountText = MakeLabel(tankBox.transform, "TANKLAR: 3", 18, textRed, true);
        MakeSmallLabel(tankBox.transform, "MAQSAD", 10, textRed);
    }

    // ─────────────────────────────────────────
    // WIN PANEL
    // ─────────────────────────────────────────
    void BuildWinPanel(Canvas canvas)
    {
        winPanel = MakePanel(canvas.transform, "WinPanel", militaryGreen, borderGreen);
        MakePanelTitle(winPanel.transform, "✦  LEVEL COMPLETE  ✦", textYellow, 26);
        MakeDivider(winPanel.transform, borderGreen);
        MakePanelButton(winPanel.transform, "NextLevelButton", "▶  NEXT LEVEL", militaryGreen, borderGreen, textGreen);
        MakePanelButton(winPanel.transform, "WinRestartButton", "↺  RESTART", darkBg, borderGreen, textGreen);
        MakePanelButton(winPanel.transform, "WinExitButton", "✕  EXIT", militaryRed, borderRed, textRed);

        winPanel.SetActive(false);
    }

    // ─────────────────────────────────────────
    // GAME OVER PANEL
    // ─────────────────────────────────────────
    void BuildGameOverPanel(Canvas canvas)
    {
        gameOverPanel = MakePanel(canvas.transform, "GameOverPanel", militaryRed, borderRed);
        MakePanelTitle(gameOverPanel.transform, "✦  GAME OVER  ✦", textRed, 28);
        MakeSubTitle(gameOverPanel.transform, "Vaqt tugadi. Qayta urining.", textWhite, 14);
        MakeDivider(gameOverPanel.transform, borderRed);
        MakePanelButton(gameOverPanel.transform, "GameOverRestartButton", "↺  RESTART", militaryRed, borderRed, textRed);
        MakePanelButton(gameOverPanel.transform, "GameOverExitButton", "✕  EXIT", darkBg, borderRed, textWhite);

        gameOverPanel.SetActive(false);
    }

    // ─────────────────────────────────────────
    // MISSION COMPLETE PANEL
    // ─────────────────────────────────────────
    void BuildMissionCompletePanel(Canvas canvas)
    {
        missionCompletePanel = MakePanel(canvas.transform, "MissionCompletePanel", militaryBlue, borderBlue);
        MakePanelTitle(missionCompletePanel.transform, "✦  MISSION COMPLETE  ✦", textYellow, 26);
        MakeSubTitle(missionCompletePanel.transform, "Congratulations! Siz g'olib bo'ldingiz!", textBlue, 15);
        MakeDivider(missionCompletePanel.transform, borderBlue);
        MakePanelButton(missionCompletePanel.transform, "RestartGameButton", "↺  RESTART GAME", militaryBlue, borderBlue, textBlue);
        MakePanelButton(missionCompletePanel.transform, "MissionExitButton", "✕  EXIT", militaryRed, borderRed, textRed);

        missionCompletePanel.SetActive(false);
    }

    // ─────────────────────────────────────────
    // GameManager ga ulash
    // ─────────────────────────────────────────
    void LinkToGameManager()
    {
        if (gm == null) return;

        gm.levelText = levelText;
        gm.timerText = timerText;
        gm.tankCountText = tankCountText;
        gm.winPanel = winPanel;
        gm.gameOverPanel = gameOverPanel;
        gm.missionCompletePanel = missionCompletePanel;

        // Buttonlarni topamiz
        gm.nextLevelButton = winPanel.transform.Find("NextLevelButton")?.GetComponent<Button>();
        gm.winRestartButton = winPanel.transform.Find("WinRestartButton")?.GetComponent<Button>();
        gm.winExitButton = winPanel.transform.Find("WinExitButton")?.GetComponent<Button>();
        gm.gameOverRestartButton = gameOverPanel.transform.Find("GameOverRestartButton")?.GetComponent<Button>();
        gm.gameOverExitButton = gameOverPanel.transform.Find("GameOverExitButton")?.GetComponent<Button>();
        gm.restartGameButton = missionCompletePanel.transform.Find("RestartGameButton")?.GetComponent<Button>();
        gm.missionExitButton = missionCompletePanel.transform.Find("MissionExitButton")?.GetComponent<Button>();

        // [YANGI QO'SHILGAN QATOR]: GameManager'dagi button click hodisalarini bog'lash
        gm.RegisterButtons();
    }

    // ─────────────────────────────────────────
    // Yordamchi metodlar
    // ─────────────────────────────────────────

    GameObject MakeBox(Transform parent, string name,
        Vector2 anchorMin, Vector2 anchorMax,
        Vector2 anchoredPos, Vector2 size,
        Color bg, Color border)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = anchorMin;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        Image img = go.GetComponent<Image>();
        img.color = bg;

        // Border
        GameObject borderGo = new GameObject("Border", typeof(RectTransform), typeof(Image));
        borderGo.transform.SetParent(go.transform, false);
        RectTransform brt = borderGo.GetComponent<RectTransform>();
        brt.anchorMin = Vector2.zero;
        brt.anchorMax = Vector2.one;
        brt.offsetMin = Vector2.zero;
        brt.offsetMax = Vector2.zero;
        Image bImg = borderGo.GetComponent<Image>();
        bImg.color = new Color(border.r, border.g, border.b, 0.6f);
        borderGo.AddComponent<Outline>().effectColor = border;

        return go;
    }

    TextMeshProUGUI MakeLabel(Transform parent, string text, int size, Color color, bool center = false)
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
        tmp.alignment = center ? TextAlignmentOptions.Center : TextAlignmentOptions.Left;
        return tmp;
    }

    void MakeSmallLabel(Transform parent, string text, int size, Color color)
    {
        GameObject go = new GameObject("SmallLabel", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(0.5f, 1);
        rt.anchoredPosition = new Vector2(0, -2);
        rt.sizeDelta = new Vector2(0, 14);
        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = new Color(color.r, color.g, color.b, 0.7f);
        tmp.alignment = TextAlignmentOptions.Center;
    }

    GameObject MakePanel(Transform parent, string name, Color bg, Color border)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
        panel.transform.SetParent(parent, false);

        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(420, 320);

        Image img = panel.GetComponent<Image>();
        img.color = bg;

        Outline outline = panel.AddComponent<Outline>();
        outline.effectColor = border;
        outline.effectDistance = new Vector2(2, 2);

        VerticalLayoutGroup vlg = panel.GetComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(24, 24, 24, 24);
        vlg.spacing = 14;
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
    }

    void MakeDivider(Transform parent, Color color)
    {
        GameObject go = new GameObject("Divider", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 2);
        go.GetComponent<Image>().color = new Color(color.r, color.g, color.b, 0.5f);
    }

    void MakePanelButton(Transform parent, string name, string label, Color bg, Color border, Color textColor)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 48);

        Image img = go.GetComponent<Image>();
        img.color = bg;

        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = border;
        outline.effectDistance = new Vector2(1, 1);

        Button btn = go.GetComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.highlightedColor = new Color(border.r, border.g, border.b, 0.4f);
        cb.pressedColor = new Color(border.r * 0.6f, border.g * 0.6f, border.b * 0.6f, 1f);
        btn.colors = cb;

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
    }
}