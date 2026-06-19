using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Level sozlamalari")]
    public int totalLevels = 10;
    public int startingTankCount = 3;       // 1-levelda 3 tank
    public int tanksPerLevelIncrease = 2;   // Har levelda +2 tank
    public float startingTime = 60f;        // 1-levelda 60 sekund
    public float timePerLevelIncrease = 30f;// Har levelda +30 sekund

    [Header("Tank Spawner")]
    public TankSpawner tankSpawner;         // TankSpawner scriptini ulang

    [Header("UI Elementlar")]
    public Text levelText;
    public Text timerText;
    public Text tankCountText;

    // Panel'lar
    public GameObject winPanel;             // NEXT LEVEL paneli
    public GameObject gameOverPanel;        // GAME OVER paneli
    public GameObject missionCompletePanel; // MISSION COMPLETE paneli

    // Win panel buttonlari
    public Button nextLevelButton;
    public Button winRestartButton;
    public Button winExitButton;

    // Game Over panel buttonlari
    public Button gameOverRestartButton;
    public Button gameOverExitButton;

    // Mission Complete panel buttonlari
    public Button restartGameButton;
    public Button missionExitButton;

    // Ichki holat
    private int currentLevel = 1;
    private float timeRemaining;
    private int tanksRemaining;
    private bool gameActive = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Button listeners
        if (nextLevelButton) nextLevelButton.onClick.AddListener(NextLevel);
        if (winRestartButton) winRestartButton.onClick.AddListener(RestartGame);
        if (winExitButton) winExitButton.onClick.AddListener(ExitGame);

        if (gameOverRestartButton) gameOverRestartButton.onClick.AddListener(RestartGame);
        if (gameOverExitButton) gameOverExitButton.onClick.AddListener(ExitGame);

        if (restartGameButton) restartGameButton.onClick.AddListener(RestartGame);
        if (missionExitButton) missionExitButton.onClick.AddListener(ExitGame);

        HideAllPanels();
        StartLevel(currentLevel);
    }

    void Update()
    {
        if (!gameActive) return;

        // Taymer
        timeRemaining -= Time.deltaTime;
        UpdateTimerUI();

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            GameOver();
        }
    }

    // ───────────────────────────────────────────
    // Level boshlanishi
    // ───────────────────────────────────────────
    void StartLevel(int level)
    {
        HideAllPanels();

        int tankCount = startingTankCount + (level - 1) * tanksPerLevelIncrease;
        timeRemaining = startingTime + (level - 1) * timePerLevelIncrease;
        tanksRemaining = tankCount;

        UpdateLevelUI();
        UpdateTankCountUI();

        // TankSpawner ga nechta tank chiqarishini aytamiz
        if (tankSpawner != null)
            tankSpawner.SpawnTanks(tankCount);

        gameActive = true;
        Debug.Log($"Level {level} boshlandi | Tanklar: {tankCount} | Vaqt: {timeRemaining}s");
    }

    // ───────────────────────────────────────────
    // Tank yo'q qilinganda chaqiriladi (RPG7Projectile dan)
    // ───────────────────────────────────────────
    public void OnTankDestroyed()
    {
        if (!gameActive) return;

        tanksRemaining--;
        UpdateTankCountUI();
        Debug.Log($"Tank yo'q qilindi. Qoldi: {tanksRemaining}");

        if (tanksRemaining <= 0)
        {
            LevelComplete();
        }
    }

    // ───────────────────────────────────────────
    // Level tugadi — g'alaba
    // ───────────────────────────────────────────
    void LevelComplete()
    {
        gameActive = false;

        if (currentLevel >= totalLevels)
        {
            MissionComplete();
        }
        else
        {
            winPanel.SetActive(true);
        }
    }

    // ───────────────────────────────────────────
    // Vaqt tugadi — mag'lubiyat
    // ───────────────────────────────────────────
    void GameOver()
    {
        gameActive = false;
        gameOverPanel.SetActive(true);
        Debug.Log("GAME OVER");
    }

    // ───────────────────────────────────────────
    // Barcha 10 level tugadi
    // ───────────────────────────────────────────
    void MissionComplete()
    {
        missionCompletePanel.SetActive(true);
        Debug.Log("MISSION COMPLETE!");
    }

    // ───────────────────────────────────────────
    // Buttonlar
    // ───────────────────────────────────────────
    void NextLevel()
    {
        currentLevel++;
        StartLevel(currentLevel);
    }

    void RestartGame()
    {
        currentLevel = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void ExitGame()
    {
        Application.Quit();
        Debug.Log("O'yindan chiqildi");
    }

    // ───────────────────────────────────────────
    // UI yangilash
    // ───────────────────────────────────────────
    void UpdateLevelUI()
    {
        if (levelText) levelText.text = $"LEVEL {currentLevel} / {totalLevels}";
    }

    void UpdateTimerUI()
    {
        if (timerText)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            timerText.text = $"{minutes:00}:{seconds:00}";
        }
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
}
