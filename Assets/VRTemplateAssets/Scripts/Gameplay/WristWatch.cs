using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Наручные «часы» на левом контроллере: таймер прохождения и подсказки.
/// Экран плавно появляется, когда запястье поднесено к лицу, и гаснет, когда рука опущена.
/// Подсказка выдаётся касанием экрана (лучом или пальцем) другой рукой, с кулдауном.
/// </summary>
public class WristWatch : MonoBehaviour
{
    [Header("Экран")]
    [SerializeField] private Transform screen;
    [SerializeField] private CanvasGroup screenGroup;
    [SerializeField] private Collider tapArea;
    [SerializeField] private XRSimpleInteractable tapInteractable;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private TMP_Text statusText;

    [Header("Модель контроллера")]
    [Tooltip("Меши контроллера, которые прячутся, пока экран часов поднят")]
    [SerializeField] private GameObject controllerModel;

    [Header("Появление экрана")]
    // Мировые единицы: риг увеличен в 3 раза, поэтому 1.9 — это примерно 0.63 м от глаз.
    [SerializeField] private float showDistance = 1.9f;
    [SerializeField] private float minFacing = 0.35f;
    [SerializeField] private float fadeSpeed = 9f;

    [Header("Подсказки")]
    [SerializeField] private string[] hints;
    [SerializeField] private float cooldownSeconds = 60f;

    private Transform head;
    private int hintIndex = -1;
    private float cooldownEnd;
    private float alpha = -1f;

    private void Awake()
    {
        if (screen == null)
            screen = transform;

        if (tapInteractable == null)
            tapInteractable = GetComponentInChildren<XRSimpleInteractable>(true);

        if (tapArea == null && tapInteractable != null)
            tapArea = tapInteractable.GetComponent<Collider>();

        if (tapInteractable != null)
            tapInteractable.selectEntered.AddListener(OnSelectEntered);

        // Если ссылка не задана, ищем меши контроллера вверх по иерархии:
        // ClickArea -> ScreenRoot -> LeftWatch -> Left Controller.
        if (controllerModel == null)
        {
            Transform controller = transform.parent != null
                ? transform.parent.parent != null
                    ? transform.parent.parent.parent
                    : null
                : null;
            if (controller != null)
            {
                Transform visual = controller.Find("Left Controller Visual/UniversalController");
                if (visual != null)
                    controllerModel = visual.gameObject;
            }
        }

        Camera camera = Camera.main;
        if (camera != null)
            head = camera.transform;

        alpha = 0f;
        ApplyAlpha();
        RefreshStatus();
    }

    private void OnDestroy()
    {
        if (tapInteractable != null)
            tapInteractable.selectEntered.RemoveListener(OnSelectEntered);
    }

    private void Update()
    {
        UpdateVisibility();
        UpdateTimer();
        RefreshStatus();
    }

    /// <summary>Показать следующую подсказку. Можно вызывать и из других скриптов.</summary>
    public void ShowNextHint()
    {
        if (hints == null || hints.Length == 0)
        {
            SetHintText("Подсказок нет");
            return;
        }

        float now = Time.timeSinceLevelLoad;

        if (now < cooldownEnd)
            return;

        if (hintIndex >= hints.Length - 1)
        {
            SetHintText(hints[hints.Length - 1]);
            return;
        }

        hintIndex++;
        SetHintText(hints[hintIndex]);
        cooldownEnd = now + cooldownSeconds;
        RefreshStatus();
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        // Экран выключен — нажатие игнорируем.
        if (alpha < 0.5f)
            return;

        ShowNextHint();
    }

    private void UpdateVisibility()
    {
        bool raised = false;

        if (head != null && screen != null)
        {
            Vector3 toHead = head.position - screen.position;
            float distance = toHead.magnitude;

            // Текст на канвасе читается с обратной стороны от оси Z, поэтому экран
            // считается поднятым, когда голова находится со стороны лицевой плоскости.
            if (distance > 0.0001f && distance <= showDistance)
                raised = Vector3.Dot(screen.forward, toHead / distance) <= -minFacing;
        }

        alpha = Mathf.MoveTowards(alpha, raised ? 1f : 0f, fadeSpeed * Time.deltaTime);
        ApplyAlpha();
    }

    private void ApplyAlpha()
    {
        if (screenGroup != null)
            screenGroup.alpha = alpha;

        if (tapArea != null)
            tapArea.enabled = alpha > 0.5f;

        // Пока экран поднят, прячем меши контроллера: иначе они закрывают таймер.
        if (controllerModel != null)
            controllerModel.SetActive(alpha <= 0.5f);
    }

    private void UpdateTimer()
    {
        if (timerText != null)
            timerText.text = GameTimer.Format(GameTimer.Elapsed);
    }

    private void SetHintText(string value)
    {
        if (hintText != null)
            hintText.text = value;
    }

    private void RefreshStatus()
    {
        if (statusText == null)
            return;

        if (hints == null || hints.Length == 0)
        {
            statusText.text = string.Empty;
            return;
        }

        if (hintIndex < 0)
        {
            statusText.text = "Коснитесь экрана";
            return;
        }

        string counter = (hintIndex + 1) + "/" + hints.Length;

        if (hintIndex >= hints.Length - 1)
        {
            float leftLast = cooldownEnd - Time.timeSinceLevelLoad;
            statusText.text = leftLast > 0f
                ? counter + " · ещё " + Mathf.CeilToInt(leftLast) + " с"
                : "Подсказки закончились";
            return;
        }

        float left = cooldownEnd - Time.timeSinceLevelLoad;
        statusText.text = left > 0f
            ? counter + " · ещё " + Mathf.CeilToInt(left) + " с"
            : counter + " · готово";
    }
}
