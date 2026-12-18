using System.ComponentModel.DataAnnotations;
using FilmFlow.Core.Enums;

namespace FilmFlow.Web.Models;

public class ProductionInputModel : IValidatableObject
{
    [Required(ErrorMessage = "Заглавието е задължително.")]
    [StringLength(200, ErrorMessage = "Заглавието може да е до 200 знака.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Описанието може да е до 2000 знака.")]
    public string? Description { get; set; }

    public ProductionStatus Status { get; set; } = ProductionStatus.Planning;
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }

    [Range(0, 1000000000, ErrorMessage = "Бюджетът трябва да е между 0 и 1 000 000 000.")]
    public decimal Budget { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate.HasValue && EndDate.HasValue && EndDate < StartDate)
            yield return new ValidationResult(
                "Крайната дата не може да е преди началната.", new[] { nameof(EndDate) });
    }
}

public class ProductionViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ProductionStatus Status { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public decimal Budget { get; set; }
    public string ProducerId { get; set; } = string.Empty;
    public string ProducerName { get; set; } = string.Empty;
    public int ScenesCount { get; set; }
    public int TasksCount { get; set; }
    public bool CanManage { get; set; }
}

public class MemberModel
{
    public string UserId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class AddMemberModel
{
    [Required(ErrorMessage = "Имейлът е задължителен.")]
    [EmailAddress(ErrorMessage = "Въведете валиден имейл.")]
    public string Email { get; set; } = string.Empty;

    public CrewRole CrewRole { get; set; } = CrewRole.Other;
}
