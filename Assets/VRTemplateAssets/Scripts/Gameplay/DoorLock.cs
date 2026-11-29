using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Blocks the door while the handle is up. The door can only be grabbed
/// and rotated while the handle is held down.
/// Put this on the door leaf object (the one with the door HingeJoint).
/// </summary>
public class DoorLock : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DoorHandle _handle;
    [SerializeField] private HingeJoint _doorHinge;
    [SerializeField] private XRGrabInteractable _doorGrab;

    private void Reset()
    {
        if (_doorHinge == null)
            _doorHinge = GetComponent<HingeJoint>();
        if (_doorGrab == null)
            _doorGrab = GetComponent<XRGrabInteractable>();
    }

    private void OnEnable()
    {
        if (_handle != null)
        {
            _handle.Lowered.AddListener(OnHandleLowered);
            _handle.Raised.AddListener(OnHandleRaised);
        }

        Apply(_handle != null && _handle.IsLowered);
    }

    private void OnDisable()
    {
        if (_handle != null)
        {
            _handle.Lowered.RemoveListener(OnHandleLowered);
            _handle.Raised.RemoveListener(OnHandleRaised);
        }
    }

    private void OnHandleLowered()
    {
        Apply(true);
    }

    private void OnHandleRaised()
    {
        Apply(false);
    }

    private void Apply(bool unlocked)
    {
        if (_doorHinge == null)
            return;

        _doorHinge.useLimits = true;
        JointLimits limits = _doorHinge.limits;

        if (unlocked)
        {
            limits.min = -90f;
            limits.max = 90f;

            if (_doorGrab != null)
                _doorGrab.enabled = true;
        }
        else
        {
            float currentAngle = _doorHinge.angle;
            limits.min = currentAngle;
            limits.max = currentAngle;

            if (_doorGrab != null)
                _doorGrab.enabled = false;
        }

        _doorHinge.limits = limits;
    }
}
