namespace BarberAppointmentManager.Domain.Entities;

public class Appointment
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public int ServiceId { get; set; }
    public DateTime StartDateTime { get; set; }
    public string Status { get; set; } = "Pending";
    public string Notes { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
