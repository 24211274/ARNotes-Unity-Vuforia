using System.Collections.Generic;
using UnityEngine;

public class TaskListManager : MonoBehaviour
{
    [Header("Template")]
    public ARTaskItem taskItemTemplate;

    [Header("Layout")]
    public float startY = 35f;
    public float spacingY = 22f;
    public int maxTasks = 6;

    private readonly List<ARTaskItem> activeTasks = new List<ARTaskItem>();

    private void Awake()
    {
        if (taskItemTemplate != null)
        {
            taskItemTemplate.gameObject.SetActive(false);
        }
    }

    public void BuildFromRawText(string rawText)
    {
        ClearCurrentTasks();

        if (string.IsNullOrWhiteSpace(rawText))
        {
            return;
        }

        string[] lines = rawText.Split('\n');
        int createdCount = 0;

        foreach (string line in lines)
        {
            string cleanLabel = CleanTaskLabel(line);

            if (string.IsNullOrWhiteSpace(cleanLabel))
            {
                continue;
            }

            if (createdCount >= maxTasks)
            {
                Debug.LogWarning("Maximum task count reached: " + maxTasks);
                break;
            }

            bool checkedState = IsCheckedLine(line);

            CreateTaskItem(cleanLabel, checkedState, createdCount);
            createdCount++;
        }
    }

    private void CreateTaskItem(string label, bool checkedState, int index)
    {
        if (taskItemTemplate == null)
        {
            Debug.LogWarning("Task item template is not assigned.");
            return;
        }

        ARTaskItem newTask = Instantiate(taskItemTemplate, transform);
        newTask.gameObject.name = "TaskItem_" + (index + 1);
        newTask.gameObject.SetActive(true);

        RectTransform rectTransform = newTask.GetComponent<RectTransform>();

        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = new Vector2(0f, startY - (index * spacingY));
        }

        newTask.SetTask(label, checkedState);
        activeTasks.Add(newTask);
    }

    private void ClearCurrentTasks()
    {
        for (int i = activeTasks.Count - 1; i >= 0; i--)
        {
            if (activeTasks[i] != null)
            {
                Destroy(activeTasks[i].gameObject);
            }
        }

        activeTasks.Clear();
    }

    public string GetTasksText()
    {
        List<string> lines = new List<string>();

        foreach (ARTaskItem item in activeTasks)
        {
            if (item != null && item.gameObject.activeSelf)
            {
                lines.Add(item.GetSavedLine());
            }
        }

        return string.Join("\n", lines);
    }

    public string GetTasksForEditor()
    {
        List<string> lines = new List<string>();

        foreach (ARTaskItem item in activeTasks)
        {
            if (item != null && item.gameObject.activeSelf)
            {
                lines.Add(item.GetTaskLabel());
            }
        }

        return string.Join("\n", lines);
    }

    public void ApplySavedTasks(string savedText)
    {
        BuildFromRawText(savedText);
    }

    private bool IsCheckedLine(string line)
    {
        string clean = line.Trim();

        return clean.StartsWith("☑") ||
               clean.StartsWith("[x]") ||
               clean.StartsWith("✓");
    }

    private string CleanTaskLabel(string line)
    {
        string clean = line.Trim();

        clean = clean.Replace("☐", "");
        clean = clean.Replace("☑", "");
        clean = clean.Replace("[ ]", "");
        clean = clean.Replace("[x]", "");
        clean = clean.Replace("✓", "");

        return clean.Trim();
    }
}