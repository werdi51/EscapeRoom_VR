using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Принимает ключ от входной двери. Пока ключ не вставлен, створка заперта:
/// петля ограничена нулевым углом, захват створки выключен.
/// После вставки ключ фиксируется в замке, а створку можно тянуть рукой.
/// </summary>
public class DoorKeyReceiver : MonoBehaviour
{
    [Header("Что открываем")]
    [SerializeField] private HingeJoint doorHinge;
    [SerializeField] private XRGrabInteractable doorGrab;

    [Header("Какой ключ подходит")]
    [SerializeField] private string requiredKeyName = "Door_key";

    [Header("Куда вставлять ключ")]
    [SerializeField] private Transform snapPoint;
    [SerializeField] private Vector3 snapLocalPosition = new Vector3(0.10f, 0f, 0f);
    [SerializeField] private Vector3 snapLocalEulerAngles = new Vector3(0f, 0f, -90f);

    [Header("Состояние")]
    [SerializeField] private bool used;

    private void Awake()
    {
        if (snapPoint == null)
            snapPoint = transform;

        LockDoor();
    }

    private void LockDoor()
    {
        if (doorHinge != null)
        {
            doorHinge.useLimits = true;
            JointLimits limits = doorHinge.limits;
            limits.min = 0f;
            limits.max = 0f;
            doorHinge.limits = limits;
        }

        if (doorGrab != null)
            doorGrab.enabled = false;
    }

    private void UnlockDoor()
    {
        if (doorHinge != null)
        {
            doorHinge.useLimits = true;
            JointLimits limits = doorHinge.limits;
            limits.min = -90f;
            limits.max = 90f;
            doorHinge.limits = limits;
        }

        if (doorGrab != null)
            doorGrab.enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (used || doorHinge == null || other == null)
            return;

        // Ищем корневой объект ключа (коллайдер может быть на дочернем объекте).
        GameObject keyObject = other.attachedRigidbody != null
            ? other.attachedRigidbody.gameObject
            : other.transform.root.gameObject;

        if (keyObject == null || keyObject.name != requiredKeyName)
            return;

        XRGrabInteractable grab = keyObject.GetComponent<XRGrabInteractable>();
        if (grab == null)
            grab = keyObject.GetComponentInParent<XRGrabInteractable>();

        used = true;

        if (grab != null)
            grab.enabled = false;

        Rigidbody rb = keyObject.GetComponent<Rigidbody>();
        if (rb == null)
            rb = keyObject.GetComponentInParent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        // Фиксируем ключ в замке. Сохраняем мировой масштаб ключа.
        keyObject.transform.SetParent(snapPoint, true);
        keyObject.transform.localPosition = snapLocalPosition;
        keyObject.transform.localEulerAngles = snapLocalEulerAngles;

        foreach (Collider col in keyObject.GetComponentsInChildren<Collider>())
            col.enabled = false;

        UnlockDoor();
    }
}
