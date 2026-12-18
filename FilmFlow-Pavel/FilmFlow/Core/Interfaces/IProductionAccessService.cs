namespace FilmFlow.Core.Interfaces;

public interface IProductionAccessService
{
    /// <summary>Администратор, продуцент на продукцията или член на нейния екип.</summary>
    Task<bool> CanViewAsync(int productionId, string userId, bool isAdmin);

    /// <summary>Администратор или продуцентът, който е собственик на продукцията.</summary>
    Task<bool> CanManageAsync(int productionId, string userId, bool isAdmin);
}
