using FilmFlow.Core.Enums;

namespace FilmFlow.Core.Entities;

public class Equipment
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? SerialNumber { get; set; }
    public EquipmentStatus Status { get; set; } = EquipmentStatus.Available;

    public ICollection<EquipmentBooking> Bookings { get; set; } = new List<EquipmentBooking>();
}

public class EquipmentBooking
{
    public int Id { get; set; }

    public int EquipmentId { get; set; }
    public Equipment Equipment { get; set; } = null!;

    public int ShootingDayId { get; set; }
    public ShootingDay ShootingDay { get; set; } = null!;
}
