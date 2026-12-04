
namespace BarberAppointmentManager.Application.Interfaces;

/// <summary>
/// Defines the operations required to load and save application data.
/// </summary>
public interface IDataStore
{
    List<T> LoadList<T>(string name);

    T Load<T>(string name, Func<T> createDefault);

    void Save<T>(string name, T item);
}
