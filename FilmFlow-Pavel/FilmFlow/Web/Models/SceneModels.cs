using System.ComponentModel.DataAnnotations;
using FilmFlow.Core.Enums;

namespace FilmFlow.Web.Models;

public class SceneInputModel
{
    [Range(1, 10000, ErrorMessage = "Номерът на сцената трябва да е между 1 и 10000.")]
    public int Number { get; set; }

    [Required(ErrorMessage = "Заглавието на сцената е задължително.")]
    [StringLength(200, ErrorMessage = "Заглавието може да е до 200 знака.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Описанието може да е до 2000 знака.")]
    public string? Description { get; set; }

    public SceneSetting Setting { get; set; } = SceneSetting.Interior;
    public TimeOfDay TimeOfDay { get; set; } = TimeOfDay.Day;

    [Range(0, 1440, ErrorMessage = "Продължителността трябва да е между 0 и 1440 минути.")]
    public int EstimatedMinutes { get; set; }

    public int? LocationId { get; set; }
    public List<int> ActorIds { get; set; } = new();
}

public class SceneViewModel
{
    public int Id { get; set; }
    public int Number { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public SceneSetting Setting { get; set; }
    public TimeOfDay TimeOfDay { get; set; }
    public int EstimatedMinutes { get; set; }
    public int? LocationId { get; set; }
    public string? LocationName { get; set; }
    public List<int> ActorIds { get; set; } = new();
    public List<string> Actors { get; set; } = new();
}
