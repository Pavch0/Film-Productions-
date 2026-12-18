using System.ComponentModel.DataAnnotations;
using FilmFlow.Core.Enums;

namespace FilmFlow.Web.Models;

public class TaskInputModel
{
    [Required(ErrorMessage = "Заглавието на задачата е задължително.")]
    [StringLength(200, ErrorMessage = "Заглавието може да е до 200 знака.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Описанието може да е до 2000 знака.")]
    public string? Description { get; set; }

    public DateOnly? DueDate { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public ProductionTaskStatus Status { get; set; } = ProductionTaskStatus.ToDo;
    public string? AssignedToId { get; set; }
    public int? SceneId { get; set; }
}

public class TaskStatusModel
{
    public ProductionTaskStatus Status { get; set; }
}

public class TaskViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly? DueDate { get; set; }
    public TaskPriority Priority { get; set; }
    public ProductionTaskStatus Status { get; set; }
    public string? AssignedToId { get; set; }
    public string? AssignedToName { get; set; }
    public int? SceneId { get; set; }
    public string? SceneTitle { get; set; }
}
