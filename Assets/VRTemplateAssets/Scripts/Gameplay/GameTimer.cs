using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Общий таймер прохождения. Считает время от загрузки сцены
/// и умеет останавливаться (например, при победе).
/// </summary>
public static class GameTimer
{
    private static float stoppedAt = -1f;

    public static bool IsRunning
    {
        get { return stoppedAt < 0f; }
    }

    public static float Elapsed
    {
        get { return stoppedAt >= 0f ? stoppedAt : Time.timeSinceLevelLoad; }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        stoppedAt = -1f;

        // Новая сцена — новый забег.
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        stoppedAt = -1f;
    }

    /// Останавливает таймер (повторный вызов ничего не меняет).
    public static void Stop()
    {
        if (stoppedAt < 0f)
            stoppedAt = Time.timeSinceLevelLoad;
    }

    /// Форматирует секунды как MM:SS (или H:MM:SS, если больше часа).
    public static string Format(float seconds)
    {
        int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
        int hours = total / 3600;
        int minutes = (total % 3600) / 60;
        int secs = total % 60;

        if (hours > 0)
            return hours + ":" + minutes.ToString("00") + ":" + secs.ToString("00");

        return minutes.ToString("00") + ":" + secs.ToString("00");
    }
}
