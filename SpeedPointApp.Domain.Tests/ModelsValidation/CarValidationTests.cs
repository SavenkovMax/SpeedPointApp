using CSharpFunctionalExtensions;

namespace SpeedPointApp.Domain.Tests.ModelsValidation;

public class CarValidationTests
{
    [Fact]
    public void CarValidation_Should_ReturnResultFailure()
    {
        var registrationCode = RegistrationCode.Of("С612ВК55").Value;
        var car = Car.Create(registrationCode, "Silver", -70.0f, CarBodyType.StationWagon);

        Assert.True(car.IsFailure);
    }

    [Fact]
    public void CarValidation_Should_ThrowException_OnAttemptingGettingValue()
    {
        var registrationCode = RegistrationCode.Of("С612ВК55").Value;
        var car = Car.Create(registrationCode, "Silver", -70.0f, CarBodyType.StationWagon);

        Assert.Throws<ResultFailureException>(() => car.Value);
    }
}
