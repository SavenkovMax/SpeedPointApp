using SpeedPointApp.Domain.Abstractions.Services;
using SpeedPointApp.Domain.Models;
using System.Collections.Concurrent;

namespace SpeedPointApp.Application.Services;

public class SpeedCheckPointService : ISpeedCheckPointService
{
    private const float _speedLimit = 110.0f;
    private readonly ConcurrentBag<Car> _cars = [];

    public Task<SpeedCheckPointStatistics> GetStatisticsAsync(CancellationToken cancellationToken)
    {
        return Task.Run(() =>
        {
            var dataSnapshot = _cars.ToArray();

            if (dataSnapshot.Length == 0)
            {
                return SpeedCheckPointStatistics.Create(0.0f, 0, []).Value;
            }

            return SpeedCheckPointStatistics.Create(
                    dataSnapshot.Average(x => x.Speed),
                    dataSnapshot.Count(x => x.Speed > _speedLimit),
                    dataSnapshot
                        .GroupBy(x => x.CarBodyType)
                        .ToDictionary(x => x.Key, x => x.Count())).Value;
        }, cancellationToken);
    }

    public Task RegisterCarAsync(Car car, CancellationToken cancellationToken)
    {
        return Task.Run(() => { _cars.Add(car); }, cancellationToken);
    }

    public Task ResetDataAsync(CancellationToken cancellationToken)
    {
        return Task.Run(() => { _cars.Clear(); }, cancellationToken);
    }

}
