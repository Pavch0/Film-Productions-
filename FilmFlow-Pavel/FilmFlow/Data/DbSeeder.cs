using FilmFlow.Core.Constants;
using FilmFlow.Core.Entities;
using FilmFlow.Core.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FilmFlow.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, string? demoPassword)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        if (db.Database.IsSqlServer())
            await db.Database.MigrateAsync();
        else
            await db.Database.EnsureCreatedAsync();

        // Създаваме липсващите роли дори без демо парола.
        foreach (var role in AppRoles.All)
        {
            if (await roleManager.RoleExistsAsync(role)) continue;

            var result = await roleManager.CreateAsync(new IdentityRole(role));
            if (!result.Succeeded)
                throw new InvalidOperationException($"Неуспешно създаване на роля {role}: " +
                    string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        // Без демо парола пропускаме само примерните акаунти и данни.
        if (string.IsNullOrWhiteSpace(demoPassword))
        {
            return;
        }

        await EnsureUserAsync(db, userManager, "admin@filmflow.local", "Админ", "Админов", AppRoles.Administrator, demoPassword);
        var producer = await EnsureUserAsync(db, userManager, "producer@filmflow.local", "Иван", "Продуцентов", AppRoles.Producer, demoPassword);
        var crew = await EnsureUserAsync(db, userManager, "crew@filmflow.local", "Мария", "Екипова", AppRoles.CrewMember, demoPassword);

        if (await db.Productions.AnyAsync()) return;

        var theater = new Location { Name = "Старо читалище", Address = "ул. Примерна 1", City = "София" };
        var georgi = new Actor { FullName = "Георги Георгиев", Email = "georgi@example.com" };
        var elena = new Actor { FullName = "Елена Петрова", Email = "elena@example.com" };

        var scene1 = new Scene
        {
            Number = 1, Title = "Пристигането", Setting = SceneSetting.Exterior,
            TimeOfDay = TimeOfDay.Day, EstimatedMinutes = 90, Location = theater,
            SceneActors = { new SceneActor { Actor = georgi, CharacterName = "Борис" } }
        };
        var scene2 = new Scene
        {
            Number = 2, Title = "Разговорът", Setting = SceneSetting.Interior,
            TimeOfDay = TimeOfDay.Night, EstimatedMinutes = 120, Location = theater,
            SceneActors =
            {
                new SceneActor { Actor = georgi, CharacterName = "Борис" },
                new SceneActor { Actor = elena, CharacterName = "Мила" }
            }
        };

        var production = new Production
        {
            Title = "Последният влак",
            Description = "Демонстрационна късометражна продукция.",
            Status = ProductionStatus.PreProduction,
            StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(14)),
            EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(30)),
            Budget = 5000m,
            ProducerId = producer.Id,
            Members = { new ProductionMember { UserId = crew.Id, CrewRole = CrewRole.Cinematographer } },
            Scenes = { scene1, scene2 },
            Tasks =
            {
                new ProductionTask
                {
                    Title = "Резервирай локацията", Priority = TaskPriority.High,
                    AssignedToId = crew.Id, Scene = scene1,
                    DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7))
                }
            }
        };

        db.Productions.Add(production);
        db.EquipmentItems.Add(new Equipment { Name = "Камера Sony FX3", Category = "Камери", SerialNumber = "CAM-001" });
        await db.SaveChangesAsync();
    }

    private static async Task<ApplicationUser> EnsureUserAsync(
        AppDbContext db, UserManager<ApplicationUser> userManager, string email,
        string firstName, string lastName, string role, string password)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user != null) return user;

        user = new ApplicationUser
        {
            UserName = email, Email = email, EmailConfirmed = true,
            FirstName = firstName, LastName = lastName
        };

        // Записът и ролята на новия демо потребител се запазват заедно.
        await using var transaction = await db.Database.BeginTransactionAsync();
        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
            throw new InvalidOperationException(
                "Неуспешно създаване на потребител: " + string.Join("; ", result.Errors.Select(e => e.Description)));

        var assigned = await userManager.AddToRoleAsync(user, role);
        if (!assigned.Succeeded)
            throw new InvalidOperationException($"Грешка при задаване на роля {role}: " +
                string.Join("; ", assigned.Errors.Select(e => e.Description)));

        await transaction.CommitAsync();
        return user;
    }
}
