using System.ComponentModel.DataAnnotations;

namespace TaskFlowSuite.Shared.Models;

public enum TaskPriority { Low = 0, Medium = 1, High = 2, Critical = 3 }
public enum TaskStatusFilter { All, Active, Completed }

public class TaskItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = "General";
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public bool IsCompleted { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class CreateTaskRequest
{
    [Required(ErrorMessage = "Task title is required.")]
    [StringLength(120, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;
    [StringLength(500)]
    public string? Description { get; set; }
    [Required]
    public string Category { get; set; } = "Engineering";
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; } = DateTime.Today.AddDays(2);
}

public class DashboardSummaryDto
{
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int PendingTasks { get; set; }
    public int HighPriorityPending { get; set; }
    public double CompletionRate => TotalTasks == 0 ? 0 : Math.Round((double)CompletedTasks / TotalTasks * 100, 1);
}
