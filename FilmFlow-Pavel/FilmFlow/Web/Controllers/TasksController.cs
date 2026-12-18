using FilmFlow.Core.Entities;
using FilmFlow.Core.Interfaces;
using FilmFlow.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FilmFlow.Web.Controllers;

[Route("api/productions/{productionId:int}/tasks")]
public class TasksController : ProductionScopedController
{
    private readonly IRepository<ProductionTask> _tasks;
    private readonly IRepository<Production> _productions;
    private readonly IRepository<Scene> _scenes;

    public TasksController(
        IProductionAccessService access,
        IRepository<ProductionTask> tasks,
        IRepository<Production> productions,
        IRepository<Scene> scenes) : base(access)
    {
        _tasks = tasks;
        _productions = productions;
        _scenes = scenes;
    }

    private static IQueryable<TaskViewModel> Project(IQueryable<ProductionTask> query) =>
        query.Select(t => new TaskViewModel
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            DueDate = t.DueDate,
            Priority = t.Priority,
            Status = t.Status,
            AssignedToId = t.AssignedToId,
            AssignedToName = t.AssignedTo != null ? t.AssignedTo.FirstName + " " + t.AssignedTo.LastName : null,
            SceneId = t.SceneId,
            SceneTitle = t.Scene != null ? t.Scene.Title : null
        });

    private static void Apply(ProductionTask task, TaskInputModel model)
    {
        task.Title = model.Title.Trim();
        task.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        task.DueDate = model.DueDate;
        task.Priority = model.Priority;
        task.Status = model.Status;
        task.AssignedToId = string.IsNullOrWhiteSpace(model.AssignedToId) ? null : model.AssignedToId;
        task.SceneId = model.SceneId;
    }

    private async Task<ActionResult?> ValidateAsync(int productionId, TaskInputModel model)
    {
        var assignee = model.AssignedToId;
        if (!string.IsNullOrWhiteSpace(assignee))
        {
            var isParticipant = await _productions.AnyAsync(p => p.Id == productionId &&
                (p.ProducerId == assignee || p.Members.Any(m => m.UserId == assignee)));
            if (!isParticipant)
                ModelState.AddModelError(nameof(model.AssignedToId), "Задачата може да се възложи само на участник в продукцията.");
        }

        if (model.SceneId is int sceneId &&
            !await _scenes.AnyAsync(s => s.Id == sceneId && s.ProductionId == productionId))
            ModelState.AddModelError(nameof(model.SceneId), "Избраната сцена не е от тази продукция.");

        return ModelState.IsValid ? null : ValidationProblem(ModelState);
    }

    [HttpGet]
    public async Task<ActionResult<List<TaskViewModel>>> GetAll(int productionId)
    {
        var denied = await RequireViewAsync(productionId);
        if (denied is not null) return denied;

        return await Project(_tasks.Query().AsNoTracking()
            .Where(t => t.ProductionId == productionId)
            .OrderBy(t => t.DueDate).ThenBy(t => t.Id)).ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<TaskViewModel>> Create(int productionId, TaskInputModel model)
    {
        var denied = await RequireManageAsync(productionId);
        if (denied is not null) return denied;

        var invalid = await ValidateAsync(productionId, model);
        if (invalid is not null) return invalid;

        var task = new ProductionTask { ProductionId = productionId };
        Apply(task, model);
        await _tasks.AddAsync(task);
        await _tasks.SaveChangesAsync();

        var view = await Project(_tasks.Query().AsNoTracking().Where(t => t.Id == task.Id)).FirstAsync();
        return CreatedAtAction(nameof(GetAll), new { productionId }, view);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int productionId, int id, TaskInputModel model)
    {
        var denied = await RequireManageAsync(productionId);
        if (denied is not null) return denied;

        var task = await _tasks.Query()
            .FirstOrDefaultAsync(t => t.Id == id && t.ProductionId == productionId);
        if (task is null) return NotFound();

        var invalid = await ValidateAsync(productionId, model);
        if (invalid is not null) return invalid;

        Apply(task, model);
        await _tasks.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Статусът може да се променя и от възложения на задачата член на екипа.</summary>
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int productionId, int id, TaskStatusModel model)
    {
        var notFound = await RequireViewAsync(productionId);
        if (notFound is not null) return notFound;

        var task = await _tasks.Query()
            .FirstOrDefaultAsync(t => t.Id == id && t.ProductionId == productionId);
        if (task is null) return NotFound();

        var canManage = await Access.CanManageAsync(productionId, UserId, IsAdmin);
        if (!canManage && task.AssignedToId != UserId) return Forbidden();

        task.Status = model.Status;
        await _tasks.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int productionId, int id)
    {
        var denied = await RequireManageAsync(productionId);
        if (denied is not null) return denied;

        var task = await _tasks.Query()
            .FirstOrDefaultAsync(t => t.Id == id && t.ProductionId == productionId);
        if (task is null) return NotFound();

        _tasks.Remove(task);
        await _tasks.SaveChangesAsync();
        return NoContent();
    }
}
