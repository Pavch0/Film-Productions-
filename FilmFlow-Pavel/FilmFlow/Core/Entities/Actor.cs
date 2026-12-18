namespace FilmFlow.Core.Entities;

public class Actor
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }

    public ICollection<SceneActor> SceneActors { get; set; } = new List<SceneActor>();
}
