using FilmFlow.Core.Entities;
using FilmFlow.Core.Interfaces;
using FilmFlow.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FilmFlow.Web.Controllers;

[Route("api/productions")]
public class ProductionsController : ProductionScopedController
{
    private readonly IRepository<Production> _productions;
    private readonly IRepository<ProductionMember> _members;
    private readonly UserManager<ApplicationUser> _users;

    public ProductionsController(
        IProductionAccessService access,
        IRepository<Production> productions,
        IRepository<ProductionMember> members,
        UserManager<ApplicationUser> users) : base(access)
    {
        _productions = productions;
        _members = members;
        _users = users;
    }

    private static IQueryable<ProductionViewModel> Project(IQueryable<Production> query) =>
        query.Select(p => new ProductionViewModel
        {
            Id = p.Id,
            Title = p.Title,
            Description = p.Description,
            Status = p.Status,
            StartDate = p.StartDate,
            EndDate = p.EndDate,
            Budget = p.Budget,
            ProducerId = p.ProducerId,
            ProducerName = p.Producer.FirstName + " " + p.Producer.LastName,
            ScenesCount = p.Scenes.Count,
            TasksCount = p.Tasks.Count
        });

    private static void Apply(Production production, ProductionInputModel model)
    {
        production.Title = model.Title.Trim();
        production.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        production.Status = model.Status;
        production.StartDate = model.StartDate;
        production.EndDate = model.EndDate;
        production.Budget = model.Budget;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductionViewModel>>> GetAll()
    {
        var userId = UserId;
        var isAdmin = IsAdmin;

        var query = _productions.Query().AsNoTracking();
        if (!isAdmin)
            query = query.Where(p => p.ProducerId == userId || p.Members.Any(m => m.UserId == userId));

        var items = await Project(query.OrderByDescending(p => p.Id)).ToListAsync();
        foreach (var item in items)
            item.CanManage = isAdmin || item.ProducerId == userId;
        return items;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductionViewModel>> Get(int id)
    {
        var denied = await RequireViewAsync(id);
        if (denied is not null) return denied;

        var item = await Project(_productions.Query().AsNoTracking().Where(p => p.Id == id)).FirstAsync();
        item.CanManage = IsAdmin || item.ProducerId == UserId;
        return item;
    }

    [HttpPost]
    [Authorize(Roles = "Administrator,Producer")]
    public async Task<ActionResult<ProductionViewModel>> Create(ProductionInputModel model)
    {
        var production = new Production { ProducerId = UserId };
        Apply(production, model);

        await _productions.AddAsync(production);
        await _productions.SaveChangesAsync();

        var item = await Project(_productions.Query().AsNoTracking().Where(p => p.Id == production.Id)).FirstAsync();
        item.CanManage = true;
        return CreatedAtAction(nameof(Get), new { id = production.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProductionInputModel model)
    {
        var denied = await RequireManageAsync(id);
        if (denied is not null) return denied;

        var production = await _productions.Query().FirstAsync(p => p.Id == id);
        Apply(production, model);
        await _productions.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var denied = await RequireManageAsync(id);
        if (denied is not null) return denied;

        var production = await _productions.Query().FirstAsync(p => p.Id == id);
        _productions.Remove(production);
        await _productions.SaveChangesAsync();
        return NoContent();
    }

    // ---------- Екип на продукцията ----------

    [HttpGet("{id:int}/members")]
    public async Task<ActionResult<List<MemberModel>>> GetMembers(int id)
    {
        var denied = await RequireViewAsync(id);
        if (denied is not null) return denied;

        var production = await _productions.Query().AsNoTracking()
            .Include(p => p.Producer)
            .Include(p => p.Members).ThenInclude(m => m.User)
            .FirstAsync(p => p.Id == id);

        var result = new List<MemberModel>
        {
            new()
            {
                UserId = production.ProducerId,
                Name = $"{production.Producer.FirstName} {production.Producer.LastName}",
                Email = production.Producer.Email ?? string.Empty,
                Role = "Producer"
            }
        };

        result.AddRange(production.Members.Select(m => new MemberModel
        {
            UserId = m.UserId,
            Name = $"{m.User.FirstName} {m.User.LastName}",
            Email = m.User.Email ?? string.Empty,
            Role = m.CrewRole.ToString()
        }));

        return result;
    }

    [HttpPost("{id:int}/members")]
    public async Task<IActionResult> AddMember(int id, AddMemberModel model)
    {
        var denied = await RequireManageAsync(id);
        if (denied is not null) return denied;

        var user = await _users.FindByEmailAsync(model.Email.Trim());
        if (user is null)
        {
            ModelState.AddModelError(nameof(model.Email), "Не е намерен потребител с този имейл.");
            return ValidationProblem(ModelState);
        }

        var producerId = await _productions.Query().AsNoTracking()
            .Where(p => p.Id == id).Select(p => p.ProducerId).FirstAsync();
        var userId = user.Id;
        var alreadyIn = producerId == userId ||
                        await _members.AnyAsync(m => m.ProductionId == id && m.UserId == userId);
        if (alreadyIn)
        {
            ModelState.AddModelError(nameof(model.Email), "Потребителят вече участва в продукцията.");
            return ValidationProblem(ModelState);
        }

        await _members.AddAsync(new ProductionMember
        {
            ProductionId = id,
            UserId = userId,
            CrewRole = model.CrewRole
        });
        await _members.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}/members/{userId}")]
    public async Task<IActionResult> RemoveMember(int id, string userId)
    {
        var denied = await RequireManageAsync(id);
        if (denied is not null) return denied;

        var member = await _members.Query()
            .FirstOrDefaultAsync(m => m.ProductionId == id && m.UserId == userId);
        if (member is null) return NotFound();

        _members.Remove(member);
        await _members.SaveChangesAsync();
        return NoContent();
    }
}
