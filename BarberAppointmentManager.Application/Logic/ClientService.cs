using BarberAppointmentManager.Data;
using BarberAppointmentManager.Domain.Entities;
using BarberAppointmentManager.Domain.Enums;

namespace BarberAppointmentManager.Logic;

public class ClientService
{
    private readonly AppData data;
    public ClientService(AppData data) => this.data = data;

    public List<Client> Search(string? text)
    {
        IEnumerable<Client> query = data.Clients;
        if (!string.IsNullOrWhiteSpace(text))
        {
            string t = text.Trim();
            query = query.Where(c => c.Name.Contains(t, StringComparison.OrdinalIgnoreCase) ||
                                     c.Phone.Contains(t, StringComparison.OrdinalIgnoreCase));
        }
        return query.OrderBy(c => c.Name).ToList();
    }

    public OperationResult Add(string? name, string? phone)
    {
        name = name?.Trim() ?? "";
        phone = phone?.Trim() ?? "";
        if (name.Length == 0 || phone.Length == 0) return OperationResult.Fail("Enter the client's name and phone number.");
        if (data.Clients.Any(c => c.Phone.Trim() == phone)) return OperationResult.Fail("A client with this phone number already exists.");

        data.Clients.Add(new Client { Id = AppData.NextId(data.Clients.Select(c => c.Id)), Name = name, Phone = phone });
        data.Save();
        return OperationResult.Ok($"{name} added.");
    }

    public OperationResult CanDelete(int id)
    {
        if (data.Clients.All(c => c.Id != id)) return OperationResult.Fail("Client not found.");
        if (data.Appointments.Any(a => a.ClientId == id && a.Status != AppointmentStatus.Cancelled))
            return OperationResult.Fail("This client has active appointments. Cancel them first.");
        return OperationResult.Ok();
    }

    public OperationResult Delete(int id)
    {
        var check = CanDelete(id);
        if (!check.Success) return check;
        data.Clients.RemoveAll(c => c.Id == id);
        data.Save();
        return OperationResult.Ok("Client deleted.");
    }
}
