
namespace BarberAppointmentManager.Domain.Entities;

public class Client
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public override string ToString() => $"{Name} - {Phone}";
}