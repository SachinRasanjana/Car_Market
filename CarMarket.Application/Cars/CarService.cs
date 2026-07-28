using CarMarket.Domain.Entities;

namespace CarMarket.Application.Cars;

internal sealed class CarService(ICarRepository repository) : ICarService
{
    public async Task<IReadOnlyList<CarResponse>> GetAllAsync(CancellationToken cancellationToken) =>
        (await repository.GetAllAsync(cancellationToken)).Select(ToResponse).ToList();

    public async Task<CarResponse?> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        var car = await repository.GetByIdAsync(id, cancellationToken);
        return car is null ? null : ToResponse(car);
    }

    public async Task<CarResponse> CreateAsync(CarRequest request, CancellationToken cancellationToken)
    {
        var car = ToEntity(request);
        await repository.CreateAsync(car, cancellationToken);
        return ToResponse(car);
    }

    public async Task<CarResponse?> UpdateAsync(string id, CarRequest request, CancellationToken cancellationToken)
    {
        if (!string.Equals(id, request.Id, StringComparison.Ordinal))
            throw new ArgumentException("The route id must match the request body id.", nameof(request));

        if (await repository.GetByIdAsync(id, cancellationToken) is null)
            return null;

        var car = ToEntity(request);
        await repository.UpdateAsync(car, cancellationToken);
        return ToResponse(car);
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken)
    {
        if (await repository.GetByIdAsync(id, cancellationToken) is null)
            return false;

        await repository.DeleteAsync(id, cancellationToken);
        return true;
    }

    private static Car ToEntity(CarRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Id) || string.IsNullOrWhiteSpace(request.Make) ||
            string.IsNullOrWhiteSpace(request.Model) || string.IsNullOrWhiteSpace(request.Type) ||
            string.IsNullOrWhiteSpace(request.Driver) || string.IsNullOrWhiteSpace(request.Specifications?.Engine))
            throw new ArgumentException("Id, make, model, type, driver, and specifications.engine are required.", nameof(request));

        if (request.Year is < 1886 or > 9999 || request.Specifications.Horsepower < 0 ||
            request.Specifications.TopSpeedKmh < 0 || request.Specifications.WeightKg <= 0)
            throw new ArgumentException("Year and specification values are invalid.", nameof(request));

        return new Car(
            request.Id,
            request.Make,
            request.Model,
            request.Year,
            request.Type,
            request.Driver,
            new CarSpecifications(
                request.Specifications.Engine,
                request.Specifications.Horsepower,
                request.Specifications.TopSpeedKmh,
                request.Specifications.WeightKg),
            request.Features?.Where(feature => !string.IsNullOrWhiteSpace(feature)).ToArray() ?? [],
            request.IsEngineRunning);
    }

    private static CarResponse ToResponse(Car car) => new(
        car.Id, car.Make, car.Model, car.Year, car.Type, car.Driver,
        new CarSpecificationsResponse(car.Specifications.Engine, car.Specifications.Horsepower,
            car.Specifications.TopSpeedKmh, car.Specifications.WeightKg),
        car.Features, car.IsEngineRunning);
}
