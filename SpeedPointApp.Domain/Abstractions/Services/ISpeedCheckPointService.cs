namespace SpeedPointApp.Domain.Abstractions.Services;

public interface ISpeedCheckPointService
{
    Task RegisterCarAsync(Car car, CancellationToken cancellationToken = default);
    Task ResetDataAsync(CancellationToken cancellationToken = default);
    Task<SpeedCheckPointStatistics> GetStatisticsAsync(CancellationToken cancellationToken = default);
}
