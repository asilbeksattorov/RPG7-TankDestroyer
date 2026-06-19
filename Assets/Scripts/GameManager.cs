using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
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
    }

    void Start()
    {
        HideAllPanels();
        StartLevel(currentLevel);
    }

    // UIManager Start() dan keyin chaqiradi
    public void RegisterButtons()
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
        if (!gameActive) return;

        timeRemaining -= Time.deltaTime;
        UpdateTimerUI();

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            GameOver();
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

        if (tankSpawner != null)
            tankSpawner.SpawnTanks(tankCount);

        gameActive = true;
        Debug.Log($"Level {level} boshlandi | Tanklar: {tankCount} | Vaqt: {timeRemaining}s");
    }

    public void TankKilled()
    {
        if (!gameActive) return;

        tanksRemaining--;
        UpdateTankCountUI();
        Debug.Log($"Tank yo'q qilindi. Qoldi: {tanksRemaining}");

        if (tanksRemaining <= 0)
            LevelComplete();
    }

    public void UseAmmo()
    {
        Debug.Log("Ammo ishlatildi");
    }

    void LevelComplete()
    {
        gameActive = false;

        if (currentLevel >= totalLevels)
            MissionComplete();
        else
        {
            winPanel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void GameOver()
    {
        gameActive = false;
        gameOverPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Debug.Log("GAME OVER");
    }

    void MissionComplete()
    {
        missionCompletePanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Debug.Log("MISSION COMPLETE!");
    }

    void NextLevel()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        currentLevel++;
        StartLevel(currentLevel);
    }

    void RestartGame()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        currentLevel = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void ExitGame()
    {
        Application.Quit();
        Debug.Log("O'yindan chiqildi");
    }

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
