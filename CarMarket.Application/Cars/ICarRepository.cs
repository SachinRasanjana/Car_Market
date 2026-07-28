using CarMarket.Domain.Entities;

namespace CarMarket.Application.Cars;

public interface ICarRepository
{
    Task<IReadOnlyList<Car>> GetAllAsync(CancellationToken cancellationToken);
    Task<Car?> GetByIdAsync(string id, CancellationToken cancellationToken);
    Task CreateAsync(Car car, CancellationToken cancellationToken);
    Task UpdateAsync(Car car, CancellationToken cancellationToken);
    Task DeleteAsync(string id, CancellationToken cancellationToken);
}
