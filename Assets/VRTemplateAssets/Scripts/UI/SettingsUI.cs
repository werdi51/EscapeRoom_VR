using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [Header("Громкость")]
    [SerializeField] private TMP_Text volumeLabel;
    [SerializeField] private Button volumeMinus;
    [SerializeField] private Button volumePlus;

    [Header("Режим поворота")]
    [SerializeField] private TMP_Text turnModeLabel;
    [SerializeField] private Button turnModeButton;

    [Header("Угол шага")]
    [SerializeField] private GameObject snapGroup;
    [SerializeField] private TMP_Text snapAngleLabel;
    [SerializeField] private Button snapMinus;
    [SerializeField] private Button snapPlus;

    [Header("Скорость плавного поворота")]
    [SerializeField] private GameObject smoothGroup;
    [SerializeField] private TMP_Text smoothSpeedLabel;
    [SerializeField] private Button speedMinus;
    [SerializeField] private Button speedPlus;

    private void Awake()
    {
        if (volumeMinus != null)
            volumeMinus.onClick.AddListener(delegate { ChangeVolume(-GameSettings.VolumeStep); });

        if (volumePlus != null)
            volumePlus.onClick.AddListener(delegate { ChangeVolume(GameSettings.VolumeStep); });

        if (turnModeButton != null)
            turnModeButton.onClick.AddListener(ToggleTurnMode);

        if (snapMinus != null)
            snapMinus.onClick.AddListener(delegate { ChangeSnapAngle(-1); });

        if (snapPlus != null)
            snapPlus.onClick.AddListener(delegate { ChangeSnapAngle(1); });

        if (speedMinus != null)
            speedMinus.onClick.AddListener(delegate { ChangeSmoothSpeed(-GameSettings.SmoothSpeedStep); });

        if (speedPlus != null)
            speedPlus.onClick.AddListener(delegate { ChangeSmoothSpeed(GameSettings.SmoothSpeedStep); });
    }

    private void OnEnable()
    {
        Refresh();
    }

    private void ChangeVolume(float delta)
    {
        GameSettings.Volume = Mathf.Clamp01(GameSettings.Volume + delta);
        GameSettings.ApplyAudio();
        Refresh();
    }

    private void ToggleTurnMode()
    {
        GameSettings.Turn = GameSettings.Turn == TurnMode.Smooth ? TurnMode.Snap : TurnMode.Smooth;
        Refresh();
    }

    private void ChangeSnapAngle(int direction)
    {
        int index = GameSettings.SnapAngleIndex + direction;
        if (index < 0)
            index = GameSettings.SnapAngles.Length - 1;
        if (index >= GameSettings.SnapAngles.Length)
            index = 0;

        GameSettings.SnapAngle = GameSettings.SnapAngles[index];
        Refresh();
    }

    private void ChangeSmoothSpeed(float delta)
    {
        GameSettings.SmoothSpeed = Mathf.Clamp(
            GameSettings.SmoothSpeed + delta,
            GameSettings.MinSmoothSpeed,
            GameSettings.MaxSmoothSpeed);
        Refresh();
    }

    private void Refresh()
    {
        if (volumeLabel != null)
            volumeLabel.text = Mathf.RoundToInt(GameSettings.Volume * 100f) + "%";

        bool smooth = GameSettings.Turn == TurnMode.Smooth;

        if (turnModeLabel != null)
            turnModeLabel.text = smooth ? "Плавно" : "Резко";

        if (snapAngleLabel != null)
            snapAngleLabel.text = Mathf.RoundToInt(GameSettings.SnapAngle) + "°";

        if (smoothSpeedLabel != null)
            smoothSpeedLabel.text = Mathf.RoundToInt(GameSettings.SmoothSpeed) + "°/с";

        if (snapGroup != null)
            snapGroup.SetActive(!smooth);

        if (smoothGroup != null)
            smoothGroup.SetActive(smooth);
    }
}
