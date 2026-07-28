namespace CarMarket.Domain.Entities;

public sealed class Car
{
    public Car(
        string id,
        string make,
        string model,
        int year,
        string type,
        string driver,
        CarSpecifications specifications,
        IReadOnlyCollection<string> features,
        bool isEngineRunning)
    {
        Id = id;
        Make = make;
        Model = model;
        Year = year;
        Type = type;
        Driver = driver;
        Specifications = specifications;
        Features = features;
        IsEngineRunning = isEngineRunning;
    }

    public string Id { get; }
    public string Make { get; }
    public string Model { get; }
    public int Year { get; }
    public string Type { get; }
    public string Driver { get; }
    public CarSpecifications Specifications { get; }
    public IReadOnlyCollection<string> Features { get; }
    public bool IsEngineRunning { get; }
}

public sealed record CarSpecifications(string Engine, int Horsepower, int TopSpeedKmh, int WeightKg);
