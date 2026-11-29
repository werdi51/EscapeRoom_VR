using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Reads the handle hinge angle and reports when the handle is pressed down.
/// Put this on the handle pivot object (the small hinge that holds the lever).
/// </summary>
public class DoorHandle : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HingeJoint _hinge;

    [Header("Settings")]
    [Tooltip("Angle in degrees at which the handle counts as pressed down")]
    [SerializeField] private float _lowerAngle = 25f;

    [Header("Events")]
    public UnityEvent Lowered = new UnityEvent();
    public UnityEvent Raised = new UnityEvent();

    public bool IsLowered { get; private set; }

    private void Reset()
    {
        if (_hinge == null)
            _hinge = GetComponent<HingeJoint>();
    }

    private void Update()
    {
        float angle = transform.localEulerAngles.x;
        if (angle > 180f)
            angle -= 360f;

        bool pressed = angle >= _lowerAngle;
        if (pressed == IsLowered)
            return;

        IsLowered = pressed;

        if (pressed)
            Lowered.Invoke();
        else
            Raised.Invoke();
    }
}
