using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("Панели")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject leaderboardPanel;

    [Header("Кнопки главного меню")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button leaderboardButton;
    [SerializeField] private Button quitButton;

    [Header("Кнопки Назад")]
    [SerializeField] private Button settingsBackButton;
    [SerializeField] private Button leaderboardBackButton;

    [Header("Сцена игры")]
    [SerializeField] private string gameSceneName = "BasicScene";

    private void Start()
    {
        if (playButton != null)
            playButton.onClick.AddListener(PlayGame);

        if (settingsButton != null)
            settingsButton.onClick.AddListener(ShowSettings);

        if (leaderboardButton != null)
            leaderboardButton.onClick.AddListener(ShowLeaderboard);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);

        if (settingsBackButton != null)
            settingsBackButton.onClick.AddListener(ShowMain);

        if (leaderboardBackButton != null)
            leaderboardBackButton.onClick.AddListener(ShowMain);

        GameSettings.ApplyAudio();
        ShowMain();
    }

    public void ShowMain()
    {
        SetPanel(mainPanel, true);
        SetPanel(settingsPanel, false);
        SetPanel(leaderboardPanel, false);
    }

    public void ShowSettings()
    {
        SetPanel(mainPanel, false);
        SetPanel(settingsPanel, true);
        SetPanel(leaderboardPanel, false);
    }

    public void ShowLeaderboard()
    {
        SetPanel(mainPanel, false);
        SetPanel(settingsPanel, false);
        SetPanel(leaderboardPanel, true);
    }

    private static void SetPanel(GameObject panel, bool value)
    {
        if (panel != null)
            panel.SetActive(value);
    }

    private void PlayGame()
    {
        if (string.IsNullOrEmpty(gameSceneName))
            return;

        SceneManager.LoadScene(gameSceneName);
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
