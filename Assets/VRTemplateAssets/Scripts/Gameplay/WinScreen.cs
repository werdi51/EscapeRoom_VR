using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Экран победы. Останавливает таймер, записывает результат в таблицу лидеров
/// и показывает панель с временем и кнопками.
/// </summary>
public class WinScreen : MonoBehaviour
{
    [Header("Панель")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text timeLabel;
    [SerializeField] private TMP_Text bestLabel;
    [SerializeField] private TMP_Text nameLabel;

    [Header("Кнопки")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private string menuSceneName = "MainMenu";

    private bool shown;

    private void Awake()
    {
        if (panel != null)
            panel.SetActive(false);

        if (restartButton != null)
            restartButton.onClick.AddListener(Restart);

        if (menuButton != null)
            menuButton.onClick.AddListener(ToMenu);
    }

    /// <summary>Показать экран победы. Повторные вызовы игнорируются.</summary>
    public void Show()
    {
        if (shown)
            return;

        shown = true;

        GameTimer.Stop();
        float time = GameTimer.Elapsed;

        string playerName = GameSettings.PlayerName;
        List<LeaderboardEntry> before = LeaderboardStore.Load();
        float previousBest = before.Count > 0 ? before[0].finish_time : -1f;

        LeaderboardStore.Add(playerName, time);

        List<LeaderboardEntry> after = LeaderboardStore.Load();
        bool record = after.Count > 0 &&
                      Mathf.Abs(after[0].finish_time - time) < 0.01f &&
                      (previousBest < 0f || time <= previousBest);

        if (timeLabel != null)
            timeLabel.text = "Ваше время: " + GameTimer.Format(time);

        if (nameLabel != null)
            nameLabel.text = "Результат записан: " + playerName;

        if (bestLabel != null)
        {
            if (record)
            {
                bestLabel.text = "Новый рекорд!";
            }
            else if (after.Count > 0)
            {
                bestLabel.text = "Лучшее время: " + after[0].TimeText;
            }
            else
            {
                bestLabel.text = string.Empty;
            }
        }

        if (panel != null)
            panel.SetActive(true);
    }

    private void Restart()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.buildIndex >= 0)
            SceneManager.LoadScene(scene.buildIndex);
        else
            SceneManager.LoadScene(scene.name);
    }

    private void ToMenu()
    {
        if (string.IsNullOrEmpty(menuSceneName))
            return;

        SceneManager.LoadScene(menuSceneName);
    }
}
