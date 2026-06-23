using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Level sozlamalari")]
    public int totalLevels = 10;
    public int startingTankCount = 3;
    public int tanksPerLevelIncrease = 2;
    public float startingTime = 60f;
    public float timePerLevelIncrease = 30f;

    [Header("Win Panel delay (soniya)")]
    public float winPanelDelay = 3f;

    [Header("Tank Spawner")]
    public TankSpawner tankSpawner;

    [Header("UI - Matn")]
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI tankCountText;

    [Header("UI - Panel'lar")]
    public GameObject winPanel;
    public GameObject gameOverPanel;
    public GameObject missionCompletePanel;

    [Header("Win Panel Buttonlari")]
    public Button nextLevelButton;
    public Button winRestartButton;
    public Button winExitButton;

    [Header("Game Over Panel Buttonlari")]
    public Button gameOverRestartButton;
    public Button gameOverExitButton;

    [Header("Mission Complete Panel Buttonlari")]
    public Button restartGameButton;
    public Button missionExitButton;

    private int currentLevel = 1;
    private float timeRemaining;
    private int tanksRemaining;
    private bool gameActive = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        Time.timeScale = 1f;
    }

    void Start()
    {
        DisableKnownRaycastBlockers();
        HideAllPanels();
        RegisterButtons();
        StartLevel(currentLevel);
    }

    void DisableKnownRaycastBlockers()
    {
        string[] blockerNames = { "Fader", "Crosshair" };
        foreach (string n in blockerNames)
        {
            GameObject go = GameObject.Find(n);
            if (go == null) continue;
            Image img = go.GetComponent<Image>();
            if (img != null) img.raycastTarget = false;
        }
    }

    void RegisterButtons()
    {
        if (nextLevelButton) nextLevelButton.onClick.AddListener(NextLevel);
        if (winRestartButton) winRestartButton.onClick.AddListener(RestartGame);
        if (winExitButton) winExitButton.onClick.AddListener(ExitGame);
        if (gameOverRestartButton) gameOverRestartButton.onClick.AddListener(RestartGame);
        if (gameOverExitButton) gameOverExitButton.onClick.AddListener(ExitGame);
        if (restartGameButton) restartGameButton.onClick.AddListener(RestartGame);
        if (missionExitButton) missionExitButton.onClick.AddListener(ExitGame);
    }

    void Update()
    {
        if (gameActive)
        {
            timeRemaining -= Time.deltaTime;
            UpdateTimerUI();
            if (timeRemaining <= 0f)
            {
                timeRemaining = 0f;
                GameOver();
            }
        }
        else
        {
            // FIX: Panel ochiq bo'lganda klaviatura boshqaruvi
            // ENTER → Next Level (WinPanel) yoki Restart (boshqa panellar)
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                if (winPanel != null && winPanel.activeSelf) NextLevel();
                else if (gameOverPanel != null && gameOverPanel.activeSelf) RestartGame();
                else if (missionCompletePanel != null && missionCompletePanel.activeSelf) RestartGame();
            }

            // R → Restart (har qanday panelda)
            if (Input.GetKeyDown(KeyCode.R))
            {
                if (winPanel != null && winPanel.activeSelf) RestartGame();
                else if (gameOverPanel != null && gameOverPanel.activeSelf) RestartGame();
                else if (missionCompletePanel != null && missionCompletePanel.activeSelf) RestartGame();
            }

            // SPACE → Exit (har qanday panelda)
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (winPanel != null && winPanel.activeSelf) ExitGame();
                else if (gameOverPanel != null && gameOverPanel.activeSelf) ExitGame();
                else if (missionCompletePanel != null && missionCompletePanel.activeSelf) ExitGame();
            }
        }
    }

    void StartLevel(int level)
    {
        HideAllPanels();
        int tankCount = startingTankCount + (level - 1) * tanksPerLevelIncrease;
        timeRemaining = startingTime + (level - 1) * timePerLevelIncrease;
        tanksRemaining = tankCount;
        UpdateLevelUI();
        UpdateTankCountUI();
        UpdateTimerUI();
        if (tankSpawner != null) tankSpawner.SpawnTanks(tankCount);
        gameActive = true;
        AudioManager.Instance?.PlayMusic();
        Debug.Log($"Level {level} boshlandi | Tanklar: {tankCount} | Vaqt: {timeRemaining}s");
    }

    public void TankKilled()
    {
        if (!gameActive) return;
        tanksRemaining--;
        UpdateTankCountUI();
        Debug.Log($"Tank yo'q qilindi. Qoldi: {tanksRemaining}");
        if (tanksRemaining <= 0) LevelComplete();
    }

    public void UseAmmo() => Debug.Log("Ammo ishlatildi");

    void LevelComplete()
    {
        gameActive = false;
        if (currentLevel >= totalLevels)
            Invoke(nameof(ShowMissionComplete), winPanelDelay);
        else
            Invoke(nameof(ShowWinPanel), winPanelDelay);
    }

    void ShowWinPanel()
    {
        AudioManager.Instance?.PlayWin();
        winPanel.SetActive(true);
        ShowCursor();
        // FIX: Time.timeScale = 0 EMAS — klaviatura Input ishlashi uchun
        Debug.Log("WIN! ENTER = Next Level | R = Restart | SPACE = Exit");
    }

    void ShowMissionComplete()
    {
        AudioManager.Instance?.PlayMissionComplete();
        missionCompletePanel.SetActive(true);
        ShowCursor();
        Debug.Log("MISSION COMPLETE! ENTER/R = Restart | SPACE = Exit");
    }

    void GameOver()
    {
        gameActive = false;
        AudioManager.Instance?.PlayGameOver();
        gameOverPanel.SetActive(true);
        ShowCursor();
        // FIX: Time.timeScale = 0 EMAS — klaviatura Input ishlashi uchun
        Debug.Log("GAME OVER! ENTER/R = Restart | SPACE = Exit");
    }

    void NextLevel()
    {
        HideCursor();
        currentLevel++;
        StartLevel(currentLevel);
    }

    void RestartGame()
    {
        Time.timeScale = 1f;
        HideCursor();
        currentLevel = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void ExitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
        Debug.Log("O'yindan chiqildi");
    }

    void UpdateLevelUI()
    {
        if (levelText) levelText.text = $"LEVEL {currentLevel} / {totalLevels}";
    }

    void UpdateTimerUI()
    {
        if (!timerText) return;
        float t = Mathf.Max(0f, timeRemaining);
        timerText.text = $"{Mathf.FloorToInt(t / 60f):00}:{Mathf.FloorToInt(t % 60f):00}";
    }

    void UpdateTankCountUI()
    {
        if (tankCountText) tankCountText.text = $"Tanklar: {tanksRemaining}";
    }

    void HideAllPanels()
    {
        if (winPanel) winPanel.SetActive(false);
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (missionCompletePanel) missionCompletePanel.SetActive(false);
    }

    void ShowCursor() { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
    void HideCursor() { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
}