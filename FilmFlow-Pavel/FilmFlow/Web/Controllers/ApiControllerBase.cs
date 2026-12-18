using System.Security.Claims;
using FilmFlow.Core.Constants;
using FilmFlow.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FilmFlow.Web.Controllers;

[ApiController]
[Authorize]
public abstract class ApiControllerBase : ControllerBase
{
    protected string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    protected bool IsAdmin => User.IsInRole(AppRoles.Administrator);

    protected ObjectResult Forbidden() =>
        StatusCode(StatusCodes.Status403Forbidden,
            new ProblemDetails { Title = "Нямате права за това действие.", Status = 403 });
}

/// <summary>Контролер, чиито действия са в рамките на една продукция.</summary>
public abstract class ProductionScopedController : ApiControllerBase
{
    protected readonly IProductionAccessService Access;

    protected ProductionScopedController(IProductionAccessService access)
    {
        Access = access;
    }

    protected async Task<ActionResult?> RequireViewAsync(int productionId)
    {
        if (!await Access.CanViewAsync(productionId, UserId, IsAdmin))
            return NotFound();
        return null;
    }

    protected async Task<ActionResult?> RequireManageAsync(int productionId)
    {
        var notFound = await RequireViewAsync(productionId);
        if (notFound is not null) return notFound;

        if (!await Access.CanManageAsync(productionId, UserId, IsAdmin))
            return Forbidden();
        return null;
    }
}
