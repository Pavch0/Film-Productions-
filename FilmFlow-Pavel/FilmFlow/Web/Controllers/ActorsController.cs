using FilmFlow.Core.Entities;
using FilmFlow.Core.Interfaces;
using FilmFlow.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FilmFlow.Web.Controllers;

[Route("api/actors")]
public class ActorsController : ApiControllerBase
{
    private readonly IRepository<Actor> _actors;

    public ActorsController(IRepository<Actor> actors)
    {
        _actors = actors;
    }

    private static ActorModel ToModel(Actor a) =>
        new() { Id = a.Id, FullName = a.FullName, Email = a.Email, Phone = a.Phone };

    private static void Apply(Actor actor, ActorModel model)
    {
        actor.FullName = model.FullName.Trim();
        actor.Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
        actor.Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim();
    }

    [HttpGet]
    public async Task<ActionResult<List<ActorModel>>> GetAll()
    {
        var actors = await _actors.Query().AsNoTracking().OrderBy(a => a.FullName).ToListAsync();
        return actors.Select(ToModel).ToList();
    }

    [HttpPost]
    [Authorize(Roles = "Administrator,Producer")]
    public async Task<ActionResult<ActorModel>> Create(ActorModel model)
    {
        var actor = new Actor();
        Apply(actor, model);
        await _actors.AddAsync(actor);
        await _actors.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), ToModel(actor));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrator,Producer")]
    public async Task<IActionResult> Update(int id, ActorModel model)
    {
        var actor = await _actors.Query().FirstOrDefaultAsync(a => a.Id == id);
        if (actor is null) return NotFound();

        Apply(actor, model);
        await _actors.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrator,Producer")]
    public async Task<IActionResult> Delete(int id)
    {
        var actor = await _actors.Query().FirstOrDefaultAsync(a => a.Id == id);
        if (actor is null) return NotFound();

        _actors.Remove(actor);
        await _actors.SaveChangesAsync();
        return NoContent();
    }
}
