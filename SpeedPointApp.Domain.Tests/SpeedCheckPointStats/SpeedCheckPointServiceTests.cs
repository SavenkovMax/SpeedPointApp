namespace SpeedPointApp.Domain.Tests.SpeedCheckPointStats;

public class SpeedCheckPointServiceTests : IAsyncLifetime
{
    private readonly SpeedCheckPointService _service;

    public SpeedCheckPointServiceTests()
    {
        _service = new SpeedCheckPointService();
    }

    [Fact]
    public async Task GetStatisticsAsync_HandleConcurrentAccess()
    {
        var car0 = Car.Create(RegistrationCode.Of("С612ВК55").Value, "Grey", 105.0f, CarBodyType.StationWagon).Value;
        var car1 = Car.Create(RegistrationCode.Of("С065МК78").Value, "Black", 130.0f, CarBodyType.Sedan).Value;
        var car2 = Car.Create(RegistrationCode.Of("С227НА69").Value, "White", 140.0f, CarBodyType.Crossover).Value;
        var car3 = Car.Create(RegistrationCode.Of("АО36578").Value, "Grey", 89.0f, CarBodyType.Minivan).Value;
        var car4 = Car.Create(RegistrationCode.Of("0245ОК43").Value, "White", 80.0f, CarBodyType.Truck).Value;
        var car5 = Car.Create(RegistrationCode.Of("С613ВН55").Value, "Green", 125.0f, CarBodyType.Sedan).Value;

        var cars = new Car[]
        {
            car0, car1, car2, car3, car4, car5
        };

        var expectedStatistics = SpeedCheckPointStatistics.Create(111.5f, 3000000,
            new Dictionary<CarBodyType, int>
            {
                { CarBodyType.Sedan, 2000000 },
                { CarBodyType.StationWagon, 1000000 },
                { CarBodyType.Minivan, 1000000 },
                { CarBodyType.Truck, 1000000 },
                { CarBodyType.Crossover, 1000000 }
            }).Value;

        const int numberOfProducers = 6;
        const int numberOfCarsPerWorker = 1000000;
        var producers = new Task[numberOfProducers];

        for (int i = 0; i < numberOfProducers; ++i)
        {
            int currentIndex = i;
            producers[i] = Task.Run(async () =>
            {
                for (int j = 0; j < numberOfCarsPerWorker; ++j)
                {
                    await _service.RegisterCarAsync(cars[currentIndex], CancellationToken.None);
                }
            });
        }

        await Task.WhenAll(producers);

        var statistics = await _service.GetStatisticsAsync(CancellationToken.None);

        Assert.Equal(expectedStatistics.AverageTrafficSpeed, statistics.AverageTrafficSpeed);
        Assert.Equal(expectedStatistics.CarsExceededSpeedLimit, statistics.CarsExceededSpeedLimit);
        Assert.Equal(expectedStatistics.CarBodyTypesDistribution, statistics.CarBodyTypesDistribution);
    }

    [Fact]
    public async Task ResetDataAsync_Should_ReturnEmptyStatistics()
    {
        var expectedStatistics = SpeedCheckPointStatistics.Create(0.0f, 0, []).Value;

        var car0 = Car.Create(RegistrationCode.Of("С612ВК55").Value, "Grey", 105.0f, CarBodyType.StationWagon).Value;
        var car1 = Car.Create(RegistrationCode.Of("С065МК78").Value, "Black", 130.0f, CarBodyType.Sedan).Value;
        var car2 = Car.Create(RegistrationCode.Of("С227НА69").Value, "White", 140.0f, CarBodyType.Crossover).Value;

        var cars = new Car[] { car0, car1, car2 };

        const int numberOfProducers = 3;
        const int numberOfCarsPerWorker = 100000;
        var producers = new Task[numberOfProducers];

        for (int i = 0; i < numberOfProducers; ++i)
        {
            int currentIndex = i;
            producers[i] = Task.Run(async () =>
            {
                for (int j = 0; j <  numberOfCarsPerWorker; ++j)
                {
                    await _service.RegisterCarAsync(cars[currentIndex], CancellationToken.None);
                }
            });
        }

        await Task.WhenAll(producers);

        var statistics = await _service.GetStatisticsAsync(CancellationToken.None);
        Assert.NotEmpty(statistics.CarBodyTypesDistribution);

        await _service.ResetDataAsync(CancellationToken.None);

        var emptyStatistics = await _service.GetStatisticsAsync(CancellationToken.None);
        Assert.Equal(expectedStatistics.AverageTrafficSpeed, emptyStatistics.AverageTrafficSpeed);
        Assert.Equal(expectedStatistics.CarsExceededSpeedLimit, emptyStatistics.CarsExceededSpeedLimit);
        Assert.Equal(expectedStatistics.CarBodyTypesDistribution, emptyStatistics.CarBodyTypesDistribution);
    }

    [Fact]
    public async Task ResetDataAsync_AfterInsertionHalfOfData_Should_ReturnStatisticsAboutHalfOfCars()
    {
        var car0 = Car.Create(RegistrationCode.Of("С612ВК55").Value, "Grey", 105.0f, CarBodyType.StationWagon).Value;
        var car1 = Car.Create(RegistrationCode.Of("С065МК78").Value, "Black", 130.0f, CarBodyType.Sedan).Value;
        var car2 = Car.Create(RegistrationCode.Of("С227НА69").Value, "White", 140.0f, CarBodyType.Crossover).Value;
        var car3 = Car.Create(RegistrationCode.Of("АО36578").Value, "Grey", 100.0f, CarBodyType.Minivan).Value;

        var cars = new Car[] { car0, car1, car2, car3 };

        var expectedStatistics = SpeedCheckPointStatistics.Create(120.0f, 10000,
            new Dictionary<CarBodyType, int> 
            {
                { CarBodyType.Crossover, 10000 }, 
                { CarBodyType.Minivan, 10000 }, 
            }).Value;

        const int numberOfProducers = 4;
        const int numberOfCarsPerWorker = 10000;

        var producers = new Task[numberOfProducers];

        for (int i = 0; i < numberOfProducers; ++i)
        {
            int currentIndex = i;
            if (currentIndex == (int)Math.Floor((double)numberOfProducers / 2.0d))
            {
                await Task.WhenAll(producers[0], producers[1]);
                await _service.ResetDataAsync(CancellationToken.None);
            }
            producers[i] = Task.Run(async () =>
            {
                for (int j = 0; j <  numberOfCarsPerWorker; ++j)
                {
                    await _service.RegisterCarAsync(cars[currentIndex], CancellationToken.None);
                }
            });
        }

        await Task.WhenAll(producers);

        var statistics = await _service.GetStatisticsAsync(CancellationToken.None);

        Assert.Equal(expectedStatistics.AverageTrafficSpeed, statistics.AverageTrafficSpeed);
        Assert.Equal(expectedStatistics.CarsExceededSpeedLimit, statistics.CarsExceededSpeedLimit);
        Assert.Equal(expectedStatistics.CarBodyTypesDistribution, statistics.CarBodyTypesDistribution);
    }

    public Task InitializeAsync() => Task.CompletedTask;

    async Task IAsyncLifetime.DisposeAsync()
    {
        await _service.ResetDataAsync(CancellationToken.None);
    }
}
