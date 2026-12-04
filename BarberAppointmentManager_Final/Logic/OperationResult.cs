namespace BarberAppointmentManager.Logic;

/// <summary>Outcome of a business operation: the UI only decides how to display it.</summary>
public readonly record struct OperationResult(bool Success, string Message)
{
    public static OperationResult Ok(string message = "") => new(true, message);
    public static OperationResult Fail(string message) => new(false, message);
}
