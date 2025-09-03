namespace SpeedPointApp.Domain.ValueObjects;

public class RegistrationCode : ValueObject
{
    public string Value { get; } = default!;

    private RegistrationCode(string value) => Value = value;

    public static Result<RegistrationCode> Of(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return Result.Failure<RegistrationCode>("Registration code is required");
        }

        return Result.Success(new RegistrationCode(value));
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
