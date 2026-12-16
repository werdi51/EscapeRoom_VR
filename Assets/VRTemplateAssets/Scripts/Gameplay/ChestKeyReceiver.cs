using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ChestKeyReceiver : MonoBehaviour
{
    [Header("Что открываем")]
    [SerializeField] private ChestController chest;

    [Header("Какой ключ подходит")]
    [SerializeField] private string requiredKeyName = "Chest_Key";

    [Header("Куда вставлять ключ")]
    [SerializeField] private Transform snapPoint;
    [SerializeField] private Vector3 snapLocalPosition = new Vector3(0f, 0f, 0.01f);
    [SerializeField] private Vector3 snapLocalEulerAngles = new Vector3(0f, 180f, 0f);

    [Header("Состояние")]
    [SerializeField] private bool used;

    private void Awake()
    {
        if (snapPoint == null)
            snapPoint = transform;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (used || chest == null || other == null)
            return;

        // Ищем корневой объект ключа (коллайдер может быть на дочернем объекте).
        GameObject keyObject = other.attachedRigidbody != null
            ? other.attachedRigidbody.gameObject
            : other.transform.root.gameObject;

        if (keyObject == null || keyObject.name != requiredKeyName)
            return;

        // Дополнительная страховка: принимаем только объект, который реально можно хватать (это наш ключ).
        XRGrabInteractable grab = keyObject.GetComponent<XRGrabInteractable>();
        if (grab == null)
            grab = keyObject.GetComponentInParent<XRGrabInteractable>();

        used = true;

        // Если ключ сейчас в руке/взаимодействии, выключаем захват.
        if (grab != null)
        {
            grab.enabled = false;
        }

        // Отключаем физику, чтобы ключ не падал и не улетал.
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

        // Фиксируем ключ в точке замка и запрещаем забирать обратно.
        // worldPositionStays = true сохраняет мировой масштаб ключа (замок может быть отмасштабирован).
        keyObject.transform.SetParent(snapPoint, true);
        keyObject.transform.localPosition = snapLocalPosition;
        keyObject.transform.localEulerAngles = snapLocalEulerAngles;

        // Выключаем коллайдеры ключа, чтобы не ловить повторные срабатывания.
        foreach (Collider col in keyObject.GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }

        chest.OpenChest();
    }
}
