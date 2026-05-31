namespace ClinicAppointments.Application.Common.Models;

public sealed class Result<T>
{
    public T Value { get; }
    public bool Success { get; }
    public string? Error { get; }

    private Result(T value, bool success, string? error)
    {
        Value = value;
        Success = success;
        Error = error;
    }

    public static Result<T> Ok(T value) => new(value, true, null);
    public static Result<T> Fail(string error) => new(default!, false, error);
}
