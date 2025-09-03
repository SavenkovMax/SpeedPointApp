using CSharpFunctionalExtensions;

namespace SpeedPointApp.Domain.Tests.ModelsValidation;

public class SpeedCheckPointStatisticsValidationTests
{
    [Fact]
    public void StatisticsValidation_Should_ReturnResultFailure()
    {
        var statistics = SpeedCheckPointStatistics.Create(-5.0f, 0, []);

        Assert.True(statistics.IsFailure);
    }

    [Fact]
    public void StatisticsValidation_Should_ThrowException_OnAttemptingGettingValue()
    {
        var statistics = SpeedCheckPointStatistics.Create(120.0f, -5, []);

        Assert.Throws<ResultFailureException>(() => statistics.Value);
    }
}
