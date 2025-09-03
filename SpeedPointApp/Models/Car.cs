namespace SpeedPointApp.Domain.Models;

public class Car
{
    public RegistrationCode RegistrationCode { get; private set; } = default!;
    public string Color { get; private set; } = default!;
    public float Speed { get; private set; } = default!;
    public CarBodyType CarBodyType { get; private set; } = default!;

    private Car()
    {

    }

    public static Result<Car> Create(RegistrationCode registrationCode, string color, float speed, CarBodyType type)
    {
        if (string.IsNullOrEmpty(color))
        {
            return Result.Failure<Car>("Car color is required");
        }
        if (float.IsNaN(speed) || float.IsNegative(speed) || float.Abs(speed) <= float.Epsilon)
        {
            return Result.Failure<Car>("Car speed must be positive number");
        }

        var car = new Car
        {
            RegistrationCode = registrationCode,
            Color = color,
            Speed = speed,
            CarBodyType = type
        };

        return Result.Success<Car>(car);
    }

}
