namespace CarMarket.Application.Cars;

public interface ICarService
{
    Task<IReadOnlyList<CarResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<CarResponse?> GetByIdAsync(string id, CancellationToken cancellationToken);
    Task<CarResponse> CreateAsync(CarRequest request, CancellationToken cancellationToken);
    Task<CarResponse?> UpdateAsync(string id, CarRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken);
}
