using SpeedPointApp.Domain.Abstractions;

namespace SpeedPointApp.Domain.Models;

public class SpeedCheckPointStatistics
{
    public float AverageTrafficSpeed { get; private set; } = default!;
    public int CarsExceededSpeedLimit { get; private set; } = default!;
    public Dictionary<CarBodyType, int> CarBodyTypesDistribution { get; private set; } = [];

    private SpeedCheckPointStatistics()
    {

    }

    public static Result<SpeedCheckPointStatistics> Create(
        float averageTrafficSpeed,
        int carsExceededSpeedLimit,
        Dictionary<CarBodyType, int> carBodyTypesDistribution)
    {
        if (float.IsNaN(averageTrafficSpeed) || float.IsNegative(averageTrafficSpeed))
        {
            return Result.Failure<SpeedCheckPointStatistics>("The average traffic speed can't be negative number");
        }
        if (carsExceededSpeedLimit < 0)
        {
            return Result.Failure<SpeedCheckPointStatistics>("The number of cars that exceed speed limit can't be negative");
        }

        var statistics = new SpeedCheckPointStatistics
        {
            AverageTrafficSpeed = averageTrafficSpeed,
            CarsExceededSpeedLimit = carsExceededSpeedLimit,
            CarBodyTypesDistribution = carBodyTypesDistribution
        };

        return statistics;
    }
}
