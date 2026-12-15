using System.Collections;
using UnityEngine;

public class ChestController : MonoBehaviour
{
    [Header("Крышка сундука")]
    [SerializeField] private Transform lidPivot;
    [SerializeField] private Vector3 closedLocalEuler = Vector3.zero;
    [SerializeField] private Vector3 openLocalEuler = new Vector3(-100f, 0f, 0f);
    [SerializeField] private float openDuration = 2.0f;

    [Header("Состояние")]
    [SerializeField] private bool isOpened;

    private Coroutine openRoutine;

    private void Awake()
    {
        if (lidPivot == null)
            lidPivot = transform.Find("Chest_Model/Chest_Lid_Pivot");

        // Запоминаем текущее положение как закрытое (если крышка ещё не открыта).
        if (lidPivot != null && !isOpened)
            closedLocalEuler = lidPivot.localEulerAngles;
    }

    public void OpenChest()
    {
        if (isOpened || lidPivot == null)
            return;

        isOpened = true;

        if (openRoutine != null)
            StopCoroutine(openRoutine);

        openRoutine = StartCoroutine(OpenRoutine());
    }

    private IEnumerator OpenRoutine()
    {
        Quaternion start = lidPivot.localRotation;
        Quaternion target = Quaternion.Euler(openLocalEuler);

        float t = 0f;
        while (t < openDuration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / openDuration);
            // Плавное easing-движение.
            k = k * k * (3f - 2f * k);
            lidPivot.localRotation = Quaternion.Slerp(start, target, k);
            yield return null;
        }

        lidPivot.localRotation = target;
        openRoutine = null;
    }
}
