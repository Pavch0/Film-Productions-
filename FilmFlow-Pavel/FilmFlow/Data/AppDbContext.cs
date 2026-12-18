using FilmFlow.Core.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FilmFlow.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Production> Productions => Set<Production>();
    public DbSet<ProductionMember> ProductionMembers => Set<ProductionMember>();
    public DbSet<Actor> Actors => Set<Actor>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Scene> Scenes => Set<Scene>();
    public DbSet<SceneActor> SceneActors => Set<SceneActor>();
    public DbSet<ShootingDay> ShootingDays => Set<ShootingDay>();
    public DbSet<ShootingDayScene> ShootingDayScenes => Set<ShootingDayScene>();
    public DbSet<Equipment> EquipmentItems => Set<Equipment>();
    public DbSet<EquipmentBooking> EquipmentBookings => Set<EquipmentBooking>();
    public DbSet<ProductionTask> ProductionTasks => Set<ProductionTask>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<ApplicationUser>(e =>
        {
            e.Property(u => u.FirstName).HasMaxLength(100);
            e.Property(u => u.LastName).HasMaxLength(100);
        });

        b.Entity<Production>(e =>
        {
            e.Property(p => p.Title).IsRequired().HasMaxLength(200);
            e.Property(p => p.Description).HasMaxLength(2000);
            e.Property(p => p.Budget).HasPrecision(18, 2);
            e.Property(p => p.Status).HasConversion<string>().HasMaxLength(30);
            e.HasOne(p => p.Producer).WithMany()
                .HasForeignKey(p => p.ProducerId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<ProductionMember>(e =>
        {
            e.HasKey(m => new { m.ProductionId, m.UserId });
            e.Property(m => m.CrewRole).HasConversion<string>().HasMaxLength(30);
            e.HasOne(m => m.Production).WithMany(p => p.Members)
                .HasForeignKey(m => m.ProductionId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(m => m.User).WithMany()
                .HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Actor>(e =>
        {
            e.Property(a => a.FullName).IsRequired().HasMaxLength(150);
            e.Property(a => a.Email).HasMaxLength(200);
            e.Property(a => a.Phone).HasMaxLength(30);
        });

        b.Entity<Location>(e =>
        {
            e.Property(l => l.Name).IsRequired().HasMaxLength(150);
            e.Property(l => l.Address).HasMaxLength(250);
            e.Property(l => l.City).HasMaxLength(100);
            e.Property(l => l.ContactPhone).HasMaxLength(30);
            e.Property(l => l.Notes).HasMaxLength(1000);
        });

        b.Entity<Scene>(e =>
        {
            e.Property(s => s.Title).IsRequired().HasMaxLength(200);
            e.Property(s => s.Description).HasMaxLength(2000);
            e.Property(s => s.Setting).HasConversion<string>().HasMaxLength(20);
            e.Property(s => s.TimeOfDay).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(s => new { s.ProductionId, s.Number }).IsUnique();
            e.HasOne(s => s.Production).WithMany(p => p.Scenes)
                .HasForeignKey(s => s.ProductionId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(s => s.Location).WithMany(l => l.Scenes)
                .HasForeignKey(s => s.LocationId).OnDelete(DeleteBehavior.SetNull);
        });

        b.Entity<SceneActor>(e =>
        {
            e.HasKey(sa => new { sa.SceneId, sa.ActorId });
            e.Property(sa => sa.CharacterName).HasMaxLength(150);
            e.HasOne(sa => sa.Scene).WithMany(s => s.SceneActors)
                .HasForeignKey(sa => sa.SceneId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(sa => sa.Actor).WithMany(a => a.SceneActors)
                .HasForeignKey(sa => sa.ActorId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<ShootingDay>(e =>
        {
            e.Property(d => d.Notes).HasMaxLength(1000);
            e.HasIndex(d => new { d.ProductionId, d.Date }).IsUnique();
            e.HasOne(d => d.Production).WithMany(p => p.ShootingDays)
                .HasForeignKey(d => d.ProductionId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<ShootingDayScene>(e =>
        {
            e.HasKey(x => new { x.ShootingDayId, x.SceneId });
            e.HasOne(x => x.ShootingDay).WithMany(d => d.Scenes)
                .HasForeignKey(x => x.ShootingDayId).OnDelete(DeleteBehavior.Cascade);
            // Restrict: SQL Server не позволява няколко каскадни пътя към една таблица
            e.HasOne(x => x.Scene).WithMany(s => s.ShootingDayScenes)
                .HasForeignKey(x => x.SceneId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Equipment>(e =>
        {
            e.Property(x => x.Name).IsRequired().HasMaxLength(150);
            e.Property(x => x.Category).HasMaxLength(100);
            e.Property(x => x.SerialNumber).HasMaxLength(100);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(x => x.SerialNumber).IsUnique();
        });

        b.Entity<EquipmentBooking>(e =>
        {
            e.HasIndex(x => new { x.EquipmentId, x.ShootingDayId }).IsUnique();
            e.HasOne(x => x.Equipment).WithMany(q => q.Bookings)
                .HasForeignKey(x => x.EquipmentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.ShootingDay).WithMany(d => d.EquipmentBookings)
                .HasForeignKey(x => x.ShootingDayId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<ProductionTask>(e =>
        {
            e.Property(t => t.Title).IsRequired().HasMaxLength(200);
            e.Property(t => t.Description).HasMaxLength(2000);
            e.Property(t => t.Priority).HasConversion<string>().HasMaxLength(20);
            e.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(t => t.Production).WithMany(p => p.Tasks)
                .HasForeignKey(t => t.ProductionId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(t => t.AssignedTo).WithMany()
                .HasForeignKey(t => t.AssignedToId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(t => t.Scene).WithMany()
                .HasForeignKey(t => t.SceneId).OnDelete(DeleteBehavior.NoAction);
        });
    }
}
