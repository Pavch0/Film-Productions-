using FilmFlow.Core.Enums;

namespace FilmFlow.Core.Entities;

public class ProductionTask
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly? DueDate { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public ProductionTaskStatus Status { get; set; } = ProductionTaskStatus.ToDo;

    public int ProductionId { get; set; }
    public Production Production { get; set; } = null!;

    public string? AssignedToId { get; set; }
    public ApplicationUser? AssignedTo { get; set; }

    public int? SceneId { get; set; }
    public Scene? Scene { get; set; }
}
