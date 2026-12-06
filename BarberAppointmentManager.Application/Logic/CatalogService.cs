using System.Globalization;
using BarberAppointmentManager.Data;
using BarberAppointmentManager.Domain.Entities;
using BarberAppointmentManager.Domain.Enums;

namespace BarberAppointmentManager.Logic;

/// <summary>Manages the list of services the barber offers.</summary>
public class CatalogService
{
    private readonly AppData data;
    public CatalogService(AppData data) => this.data = data;

    public List<Service> GetAll() => data.Services.OrderBy(s => s.Name).ToList();

    public static bool TryParsePrice(string? text, out decimal price)
    {
        price = 0;
        text = text?.Trim() ?? "";
        return (decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out price) ||
                decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out price)) && price >= 0;
    }

    public OperationResult Add(string? name, string? priceText)
    {
        name = name?.Trim() ?? "";
        if (name.Length == 0 || !TryParsePrice(priceText, out decimal price))
            return OperationResult.Fail("Enter a service name and a valid price.");
        if (data.Services.Any(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            return OperationResult.Fail("A service with this name already exists.");

        data.Services.Add(new Service { Id = AppData.NextId(data.Services.Select(s => s.Id)), Name = name, Price = price });
        data.Save();
        return OperationResult.Ok($"{name} added.");
    }

    public OperationResult CanDelete(int id)
    {
        if (data.Services.All(s => s.Id != id)) return OperationResult.Fail("Service not found.");
        if (data.Appointments.Any(a => a.ServiceId == id && a.Status != AppointmentStatus.Cancelled))
            return OperationResult.Fail("This service is used by an active appointment.");
        return OperationResult.Ok();
    }

    public OperationResult Delete(int id)
    {
        var check = CanDelete(id);
        if (!check.Success) return check;
        data.Services.RemoveAll(s => s.Id == id);
        data.Save();
        return OperationResult.Ok("Service deleted.");
    }
}
