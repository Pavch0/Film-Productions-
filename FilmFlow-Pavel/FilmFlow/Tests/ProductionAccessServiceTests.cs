using System.Linq.Expressions;
using FilmFlow.Core.Entities;
using FilmFlow.Core.Interfaces;
using FilmFlow.Core.Services;

namespace FilmFlow.Tests;

public class ProductionAccessServiceTests
{
    /// <summary>Просто хранилище в паметта, за да се тества бизнес логиката без база данни.</summary>
    private sealed class FakeRepository<T> : IRepository<T> where T : class
    {
        private readonly List<T> _items;

        public FakeRepository(IEnumerable<T> items) => _items = items.ToList();

        public IQueryable<T> Query() => _items.AsQueryable();
        public Task AddAsync(T entity) { _items.Add(entity); return Task.CompletedTask; }
        public void Remove(T entity) => _items.Remove(entity);
        public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate) =>
            Task.FromResult(_items.AsQueryable().Any(predicate));
        public Task<int> SaveChangesAsync() => Task.FromResult(0);
    }

    private const string ProducerId = "producer-1";
    private const string OtherProducerId = "producer-2";
    private const string CrewId = "crew-1";
    private const string StrangerId = "stranger-1";

    private static ProductionAccessService CreateService()
    {
        var production = new Production
        {
            Id = 1,
            Title = "Тестова продукция",
            ProducerId = ProducerId,
            Members = { new ProductionMember { ProductionId = 1, UserId = CrewId } }
        };

        return new ProductionAccessService(new FakeRepository<Production>(new[] { production }));
    }

    [Fact]
    public async Task Admin_CanViewAndManage_ExistingProduction()
    {
        var service = CreateService();

        Assert.True(await service.CanViewAsync(1, StrangerId, isAdmin: true));
        Assert.True(await service.CanManageAsync(1, StrangerId, isAdmin: true));
    }

    [Fact]
    public async Task Admin_CannotAccess_MissingProduction()
    {
        var service = CreateService();

        Assert.False(await service.CanViewAsync(99, StrangerId, isAdmin: true));
        Assert.False(await service.CanManageAsync(99, StrangerId, isAdmin: true));
    }

    [Fact]
    public async Task Producer_CanViewAndManage_OwnProduction()
    {
        var service = CreateService();

        Assert.True(await service.CanViewAsync(1, ProducerId, isAdmin: false));
        Assert.True(await service.CanManageAsync(1, ProducerId, isAdmin: false));
    }

    [Fact]
    public async Task Producer_CannotAccess_OtherProducersProduction()
    {
        var service = CreateService();

        Assert.False(await service.CanViewAsync(1, OtherProducerId, isAdmin: false));
        Assert.False(await service.CanManageAsync(1, OtherProducerId, isAdmin: false));
    }

    [Fact]
    public async Task CrewMember_CanView_ButCannotManage()
    {
        var service = CreateService();

        Assert.True(await service.CanViewAsync(1, CrewId, isAdmin: false));
        Assert.False(await service.CanManageAsync(1, CrewId, isAdmin: false));
    }

    [Fact]
    public async Task Stranger_CannotView()
    {
        var service = CreateService();

        Assert.False(await service.CanViewAsync(1, StrangerId, isAdmin: false));
    }
}
