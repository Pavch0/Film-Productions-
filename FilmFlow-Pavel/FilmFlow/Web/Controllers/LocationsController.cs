using FilmFlow.Core.Entities;
using FilmFlow.Core.Interfaces;
using FilmFlow.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FilmFlow.Web.Controllers;

[Route("api/locations")]
public class LocationsController : ApiControllerBase
{
    private readonly IRepository<Location> _locations;

    public LocationsController(IRepository<Location> locations)
    {
        _locations = locations;
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static LocationModel ToModel(Location l) => new()
    {
        Id = l.Id, Name = l.Name, Address = l.Address, City = l.City,
        ContactPhone = l.ContactPhone, Notes = l.Notes
    };

    private static void Apply(Location location, LocationModel model)
    {
        location.Name = model.Name.Trim();
        location.Address = Clean(model.Address);
        location.City = Clean(model.City);
        location.ContactPhone = Clean(model.ContactPhone);
        location.Notes = Clean(model.Notes);
    }

    [HttpGet]
    public async Task<ActionResult<List<LocationModel>>> GetAll()
    {
        var items = await _locations.Query().AsNoTracking().OrderBy(l => l.Name).ToListAsync();
        return items.Select(ToModel).ToList();
    }

    [HttpPost]
    [Authorize(Roles = "Administrator,Producer")]
    public async Task<ActionResult<LocationModel>> Create(LocationModel model)
    {
        var location = new Location();
        Apply(location, model);
        await _locations.AddAsync(location);
        await _locations.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), ToModel(location));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrator,Producer")]
    public async Task<IActionResult> Update(int id, LocationModel model)
    {
        var location = await _locations.Query().FirstOrDefaultAsync(l => l.Id == id);
        if (location is null) return NotFound();

        Apply(location, model);
        await _locations.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrator,Producer")]
    public async Task<IActionResult> Delete(int id)
    {
        var location = await _locations.Query().FirstOrDefaultAsync(l => l.Id == id);
        if (location is null) return NotFound();

        _locations.Remove(location);
        await _locations.SaveChangesAsync();
        return NoContent();
    }
}
