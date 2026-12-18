namespace FilmFlow.Core.Entities;

public class ShootingDay
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly CallTime { get; set; }
    public TimeOnly WrapTime { get; set; }
    public string? Notes { get; set; }

    public int ProductionId { get; set; }
    public Production Production { get; set; } = null!;

    public ICollection<ShootingDayScene> Scenes { get; set; } = new List<ShootingDayScene>();
    public ICollection<EquipmentBooking> EquipmentBookings { get; set; } = new List<EquipmentBooking>();
}

public class ShootingDayScene
{
    public int ShootingDayId { get; set; }
    public ShootingDay ShootingDay { get; set; } = null!;

    public int SceneId { get; set; }
    public Scene Scene { get; set; } = null!;

    public int OrderIndex { get; set; }
}
