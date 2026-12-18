using FilmFlow.Core.Entities;
using FilmFlow.Core.Interfaces;
using FilmFlow.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FilmFlow.Web.Controllers;

[Route("api/productions/{productionId:int}/scenes")]
public class ScenesController : ProductionScopedController
{
    private readonly IRepository<Scene> _scenes;
    private readonly IRepository<SceneActor> _sceneActors;
    private readonly IRepository<Actor> _actors;
    private readonly IRepository<Location> _locations;
    private readonly IRepository<ProductionTask> _tasks;
    private readonly IRepository<ShootingDayScene> _scheduled;

    public ScenesController(
        IProductionAccessService access,
        IRepository<Scene> scenes,
        IRepository<SceneActor> sceneActors,
        IRepository<Actor> actors,
        IRepository<Location> locations,
        IRepository<ProductionTask> tasks,
        IRepository<ShootingDayScene> scheduled) : base(access)
    {
        _scenes = scenes;
        _sceneActors = sceneActors;
        _actors = actors;
        _locations = locations;
        _tasks = tasks;
        _scheduled = scheduled;
    }

    private static IQueryable<SceneViewModel> Project(IQueryable<Scene> query) =>
        query.Select(s => new SceneViewModel
        {
            Id = s.Id,
            Number = s.Number,
            Title = s.Title,
            Description = s.Description,
            Setting = s.Setting,
            TimeOfDay = s.TimeOfDay,
            EstimatedMinutes = s.EstimatedMinutes,
            LocationId = s.LocationId,
            LocationName = s.Location != null ? s.Location.Name : null,
            ActorIds = s.SceneActors.Select(a => a.ActorId).ToList(),
            Actors = s.SceneActors.Select(a => a.Actor.FullName).ToList()
        });

    private static void Apply(Scene scene, SceneInputModel model)
    {
        scene.Number = model.Number;
        scene.Title = model.Title.Trim();
        scene.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        scene.Setting = model.Setting;
        scene.TimeOfDay = model.TimeOfDay;
        scene.EstimatedMinutes = model.EstimatedMinutes;
        scene.LocationId = model.LocationId;
    }

    private async Task<ActionResult?> ValidateAsync(int productionId, int sceneId, SceneInputModel model)
    {
        var number = model.Number;
        if (await _scenes.AnyAsync(s => s.ProductionId == productionId && s.Number == number && s.Id != sceneId))
            ModelState.AddModelError(nameof(model.Number), "Вече има сцена с този номер в продукцията.");

        if (model.LocationId is int locationId && !await _locations.AnyAsync(l => l.Id == locationId))
            ModelState.AddModelError(nameof(model.LocationId), "Избраната локация не съществува.");

        var wanted = model.ActorIds.Distinct().ToList();
        if (wanted.Count > 0)
        {
            var found = await _actors.Query().Where(a => wanted.Contains(a.Id)).CountAsync();
            if (found != wanted.Count)
                ModelState.AddModelError(nameof(model.ActorIds), "Някой от избраните актьори не съществува.");
        }

        return ModelState.IsValid ? null : ValidationProblem(ModelState);
    }

    [HttpGet]
    public async Task<ActionResult<List<SceneViewModel>>> GetAll(int productionId)
    {
        var denied = await RequireViewAsync(productionId);
        if (denied is not null) return denied;

        return await Project(_scenes.Query().AsNoTracking()
            .Where(s => s.ProductionId == productionId)
            .OrderBy(s => s.Number)).ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<SceneViewModel>> Create(int productionId, SceneInputModel model)
    {
        var denied = await RequireManageAsync(productionId);
        if (denied is not null) return denied;

        var invalid = await ValidateAsync(productionId, 0, model);
        if (invalid is not null) return invalid;

        var scene = new Scene { ProductionId = productionId };
        Apply(scene, model);
        foreach (var actorId in model.ActorIds.Distinct())
            scene.SceneActors.Add(new SceneActor { ActorId = actorId });

        await _scenes.AddAsync(scene);
        await _scenes.SaveChangesAsync();

        var view = await Project(_scenes.Query().AsNoTracking().Where(s => s.Id == scene.Id)).FirstAsync();
        return CreatedAtAction(nameof(GetAll), new { productionId }, view);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int productionId, int id, SceneInputModel model)
    {
        var denied = await RequireManageAsync(productionId);
        if (denied is not null) return denied;

        var scene = await _scenes.Query().Include(s => s.SceneActors)
            .FirstOrDefaultAsync(s => s.Id == id && s.ProductionId == productionId);
        if (scene is null) return NotFound();

        var invalid = await ValidateAsync(productionId, id, model);
        if (invalid is not null) return invalid;

        Apply(scene, model);

        var wanted = model.ActorIds.Distinct().ToList();
        foreach (var link in scene.SceneActors.Where(x => !wanted.Contains(x.ActorId)).ToList())
            _sceneActors.Remove(link);

        var toAdd = wanted.Where(a => scene.SceneActors.All(x => x.ActorId != a)).ToList();
        foreach (var actorId in toAdd)
            scene.SceneActors.Add(new SceneActor { ActorId = actorId });

        await _scenes.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int productionId, int id)
    {
        var denied = await RequireManageAsync(productionId);
        if (denied is not null) return denied;

        var scene = await _scenes.Query()
            .FirstOrDefaultAsync(s => s.Id == id && s.ProductionId == productionId);
        if (scene is null) return NotFound();

        if (await _scheduled.AnyAsync(x => x.SceneId == id))
            return Conflict(new ProblemDetails
            {
                Title = "Сцената е включена в снимачен график. Първо я махнете от него.",
                Status = 409
            });

        // Задачите към сцената остават, но без връзка към нея
        var linkedTasks = await _tasks.Query().Where(t => t.SceneId == id).ToListAsync();
        foreach (var task in linkedTasks) task.SceneId = null;

        _scenes.Remove(scene);
        await _scenes.SaveChangesAsync();
        return NoContent();
    }
}
