using FilmFlow.Core.Enums;

namespace FilmFlow.Core.Entities;

public class Scene
{
    public int Id { get; set; }
    public int Number { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public SceneSetting Setting { get; set; } = SceneSetting.Interior;
    public TimeOfDay TimeOfDay { get; set; } = TimeOfDay.Day;
    public int EstimatedMinutes { get; set; }

    public int ProductionId { get; set; }
    public Production Production { get; set; } = null!;

    public int? LocationId { get; set; }
    public Location? Location { get; set; }

    public ICollection<SceneActor> SceneActors { get; set; } = new List<SceneActor>();
    public ICollection<ShootingDayScene> ShootingDayScenes { get; set; } = new List<ShootingDayScene>();
}

public class SceneActor
{
    public int SceneId { get; set; }
    public Scene Scene { get; set; } = null!;

    public int ActorId { get; set; }
    public Actor Actor { get; set; } = null!;

    public string? CharacterName { get; set; }
}
