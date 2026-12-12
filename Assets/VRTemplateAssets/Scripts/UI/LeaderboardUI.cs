using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardUI : MonoBehaviour
{
    [Header("Список")]
    [SerializeField] private RectTransform rowsRoot;
    [SerializeField] private RectTransform rowTemplate;
    [SerializeField] private TMP_Text emptyLabel;

    [Header("Кнопки")]
    [SerializeField] private Button deleteSelectedButton;
    [SerializeField] private Button clearAllButton;

    [Header("Подтверждение")]
    [SerializeField] private GameObject confirmPanel;
    [SerializeField] private TMP_Text confirmText;
    [SerializeField] private Button confirmYesButton;
    [SerializeField] private Button confirmNoButton;

    private readonly List<RectTransform> rows = new List<RectTransform>();
    private readonly List<Image> rowImages = new List<Image>();
    private List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
    private int selected = -1;
    private Action pendingAction;

    private static readonly Color RowNormal = new Color(0.13f, 0.13f, 0.16f, 0.9f);
    private static readonly Color RowSelected = new Color(0.24f, 0.45f, 0.8f, 0.95f);

    private void Awake()
    {
        if (deleteSelectedButton != null)
            deleteSelectedButton.onClick.AddListener(OnDeleteSelected);

        if (clearAllButton != null)
            clearAllButton.onClick.AddListener(OnClearAll);

        if (confirmYesButton != null)
            confirmYesButton.onClick.AddListener(OnConfirmYes);

        if (confirmNoButton != null)
            confirmNoButton.onClick.AddListener(OnConfirmNo);

        if (confirmPanel != null)
            confirmPanel.SetActive(false);
    }

    private void OnEnable()
    {
        Refresh();
    }

    private void OnDisable()
    {
        if (confirmPanel != null)
            confirmPanel.SetActive(false);
        pendingAction = null;
    }

    public void Refresh()
    {
        entries = LeaderboardStore.Load();
        selected = -1;
        BuildRows();
        UpdateButtons();
    }

    private void BuildRows()
    {
        for (int i = 0; i < rows.Count; i++)
        {
            if (rows[i] != null)
                Destroy(rows[i].gameObject);
        }

        rows.Clear();
        rowImages.Clear();

        if (rowTemplate == null || rowsRoot == null)
            return;

        rowTemplate.gameObject.SetActive(false);

        for (int i = 0; i < entries.Count; i++)
        {
            RectTransform row = Instantiate(rowTemplate, rowsRoot);
            row.name = "Row_" + i;
            row.gameObject.SetActive(true);

            LeaderboardEntry entry = entries[i];
            int index = i;

            SetRowText(row, "PlaceText", (i + 1).ToString());
            SetRowText(row, "NameText", entry.player_name);
            SetRowText(row, "TimeText", entry.TimeText);
            SetRowText(row, "DateText", entry.DateText);

            Button button = row.GetComponent<Button>();
            if (button != null)
                button.onClick.AddListener(delegate { Select(index); });

            rows.Add(row);
            rowImages.Add(row.GetComponent<Image>());
        }

        if (emptyLabel != null)
            emptyLabel.gameObject.SetActive(entries.Count == 0);

        Highlight();
    }

    private static void SetRowText(RectTransform row, string childName, string value)
    {
        Transform child = row.Find(childName);
        if (child == null)
            return;

        TMP_Text text = child.GetComponent<TMP_Text>();
        if (text != null)
            text.text = value;
    }

    private void Select(int index)
    {
        selected = index;
        Highlight();
        UpdateButtons();
    }

    private void Highlight()
    {
        for (int i = 0; i < rowImages.Count; i++)
        {
            if (rowImages[i] == null)
                continue;

            rowImages[i].color = i == selected ? RowSelected : RowNormal;
        }
    }

    private void UpdateButtons()
    {
        bool hasSelection = selected >= 0 && selected < entries.Count;

        if (deleteSelectedButton != null)
            deleteSelectedButton.interactable = hasSelection;

        if (clearAllButton != null)
            clearAllButton.interactable = entries.Count > 0;
    }

    private void OnDeleteSelected()
    {
        if (selected < 0 || selected >= entries.Count)
            return;

        int index = selected;
        LeaderboardEntry entry = entries[index];

        ShowConfirm(
            "Удалить результат игрока «" + entry.player_name + "»?\nВремя: " + entry.TimeText,
            delegate
            {
                LeaderboardStore.RemoveAt(index);
                Refresh();
            });
    }

    private void OnClearAll()
    {
        if (entries.Count == 0)
            return;

        ShowConfirm(
            "Удалить все результаты?\nЭто действие нельзя отменить.",
            delegate
            {
                LeaderboardStore.Clear();
                Refresh();
            });
    }

    private void ShowConfirm(string message, Action action)
    {
        pendingAction = action;

        if (confirmText != null)
            confirmText.text = message;

        if (confirmPanel != null)
            confirmPanel.SetActive(true);
    }

    private void OnConfirmYes()
    {
        Action action = pendingAction;
        pendingAction = null;

        if (confirmPanel != null)
            confirmPanel.SetActive(false);

        if (action != null)
            action();
    }

    private void OnConfirmNo()
    {
        pendingAction = null;

        if (confirmPanel != null)
            confirmPanel.SetActive(false);
    }
}
