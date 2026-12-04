namespace BarberAppointmentManager.Data;

/// <summary>Persistence boundary: the rest of the app never touches files directly.</summary>
public interface IDataStore
{
    List<T> LoadList<T>(string name);
    T Load<T>(string name, Func<T> createDefault);
    void Save<T>(string name, T item);
}
