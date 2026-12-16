using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

[DefaultExecutionOrder(-50)]
public class TurnModeApplier : MonoBehaviour
{
    [SerializeField] private SnapTurnProvider snapTurn;
    [SerializeField] private ContinuousTurnProvider continuousTurn;

    private void Awake()
    {
        Apply();
    }

    private void OnEnable()
    {
        Apply();
    }

    public void Apply()
    {
        if (snapTurn == null)
            snapTurn = GetComponentInChildren<SnapTurnProvider>(true);

        if (continuousTurn == null)
            continuousTurn = GetComponentInChildren<ContinuousTurnProvider>(true);

        bool smooth = GameSettings.Turn == TurnMode.Smooth;

        if (snapTurn != null)
        {
            snapTurn.turnAmount = GameSettings.SnapAngle;
            snapTurn.enabled = !smooth;
        }

        if (continuousTurn != null)
        {
            continuousTurn.turnSpeed = GameSettings.SmoothSpeed;
            continuousTurn.enabled = smooth;
        }

        GameSettings.ApplyAudio();
    }
}
