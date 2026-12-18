using FilmFlow.Core.Enums;

namespace FilmFlow.Core.Entities;

public class Production
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ProductionStatus Status { get; set; } = ProductionStatus.Planning;
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public decimal Budget { get; set; }

    public string ProducerId { get; set; } = string.Empty;
    public ApplicationUser Producer { get; set; } = null!;

    public ICollection<ProductionMember> Members { get; set; } = new List<ProductionMember>();
    public ICollection<Scene> Scenes { get; set; } = new List<Scene>();
    public ICollection<ShootingDay> ShootingDays { get; set; } = new List<ShootingDay>();
    public ICollection<ProductionTask> Tasks { get; set; } = new List<ProductionTask>();
}

public class ProductionMember
{
    public int ProductionId { get; set; }
    public Production Production { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public CrewRole CrewRole { get; set; } = CrewRole.Other;
}
