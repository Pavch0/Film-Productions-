using FilmFlow.Core.Entities;
using FilmFlow.Core.Interfaces;

namespace FilmFlow.Core.Services;

public class ProductionAccessService : IProductionAccessService
{
    private readonly IRepository<Production> _productions;

    public ProductionAccessService(IRepository<Production> productions)
    {
        _productions = productions;
    }

    public Task<bool> CanViewAsync(int productionId, string userId, bool isAdmin)
    {
        if (isAdmin)
            return _productions.AnyAsync(p => p.Id == productionId);

        return _productions.AnyAsync(p => p.Id == productionId &&
            (p.ProducerId == userId || p.Members.Any(m => m.UserId == userId)));
    }

    public Task<bool> CanManageAsync(int productionId, string userId, bool isAdmin)
    {
        if (isAdmin)
            return _productions.AnyAsync(p => p.Id == productionId);

        return _productions.AnyAsync(p => p.Id == productionId && p.ProducerId == userId);
    }
}
