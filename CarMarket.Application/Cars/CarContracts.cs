namespace CarMarket.Application.Cars;

public sealed record CarRequest(
    string Id,
    string Make,
    string Model,
    int Year,
    string Type,
    string Driver,
    CarSpecificationsRequest Specifications,
    IReadOnlyCollection<string>? Features,
    bool IsEngineRunning);

public sealed record CarSpecificationsRequest(string Engine, int Horsepower, int TopSpeedKmh, int WeightKg);

public sealed record CarResponse(
    string Id,
    string Make,
    string Model,
    int Year,
    string Type,
    string Driver,
    CarSpecificationsResponse Specifications,
    IReadOnlyCollection<string> Features,
    bool IsEngineRunning);

public sealed record CarSpecificationsResponse(string Engine, int Horsepower, int TopSpeedKmh, int WeightKg);
