using UnityEngine;

public enum TurnMode
{
    Smooth = 0,
    Snap = 1
}

public static class GameSettings
{
    private const string KeyVolume = "settings.volume";
    private const string KeyTurnMode = "settings.turnMode";
    private const string KeySnapAngle = "settings.snapAngle";
    private const string KeySmoothSpeed = "settings.smoothSpeed";
    private const string KeyPlayerName = "settings.playerName";

    public static readonly float[] SnapAngles = { 30f, 45f, 60f };
    public const float MinSmoothSpeed = 45f;
    public const float MaxSmoothSpeed = 150f;
    public const float SmoothSpeedStep = 15f;
    public const float VolumeStep = 0.1f;

    public static float Volume
    {
        get { return PlayerPrefs.GetFloat(KeyVolume, 0.8f); }
        set
        {
            PlayerPrefs.SetFloat(KeyVolume, Mathf.Clamp01(value));
            PlayerPrefs.Save();
        }
    }

    public static TurnMode Turn
    {
        get { return (TurnMode)PlayerPrefs.GetInt(KeyTurnMode, (int)TurnMode.Smooth); }
        set
        {
            PlayerPrefs.SetInt(KeyTurnMode, (int)value);
            PlayerPrefs.Save();
        }
    }

    public static float SnapAngle
    {
        get { return PlayerPrefs.GetFloat(KeySnapAngle, 45f); }
        set
        {
            PlayerPrefs.SetFloat(KeySnapAngle, value);
            PlayerPrefs.Save();
        }
    }

    public static float SmoothSpeed
    {
        get { return PlayerPrefs.GetFloat(KeySmoothSpeed, 90f); }
        set
        {
            PlayerPrefs.SetFloat(KeySmoothSpeed, Mathf.Clamp(value, MinSmoothSpeed, MaxSmoothSpeed));
            PlayerPrefs.Save();
        }
    }

    public static string PlayerName
    {
        get { return PlayerPrefs.GetString(KeyPlayerName, "Игрок"); }
        set
        {
            PlayerPrefs.SetString(KeyPlayerName, string.IsNullOrWhiteSpace(value) ? "Игрок" : value.Trim());
            PlayerPrefs.Save();
        }
    }

    public static void ApplyAudio()
    {
        AudioListener.volume = Volume;
    }

    public static int SnapAngleIndex
    {
        get
        {
            float current = SnapAngle;
            for (int i = 0; i < SnapAngles.Length; i++)
            {
                if (Mathf.Abs(SnapAngles[i] - current) < 0.01f)
                    return i;
            }
            return 1;
        }
    }
}
