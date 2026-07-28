using System.Text.Json;
using CarMarket.Application.Cars;
using CarMarket.Domain.Entities;
using Npgsql;
using NpgsqlTypes;

namespace CarMarket.Infrastructure.Persistence;

internal sealed class PostgresCarRepository(NpgsqlDataSource dataSource) : ICarRepository
{
    public async Task<IReadOnlyList<Car>> GetAllAsync(CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("SELECT * FROM car_get_all()");
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var cars = new List<Car>();
        while (await reader.ReadAsync(cancellationToken))
            cars.Add(ReadCar(reader));

        return cars;
    }

    public async Task<Car?> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("SELECT * FROM car_get_by_id(@p_id)");
        command.Parameters.AddWithValue("p_id", id);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? ReadCar(reader) : null;
    }

    public async Task CreateAsync(Car car, CancellationToken cancellationToken)
    {
        await using var command = CreateWriteCommand("CALL car_create(@p_id, @p_make, @p_model, @p_year, @p_type, @p_driver, @p_engine, @p_horsepower, @p_top_speed_kmh, @p_weight_kg, @p_features, @p_is_engine_running)", car);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task UpdateAsync(Car car, CancellationToken cancellationToken)
    {
        await using var command = CreateWriteCommand("CALL car_update(@p_id, @p_make, @p_model, @p_year, @p_type, @p_driver, @p_engine, @p_horsepower, @p_top_speed_kmh, @p_weight_kg, @p_features, @p_is_engine_running)", car);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task DeleteAsync(string id, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("CALL car_delete(@p_id)");
        command.Parameters.AddWithValue("p_id", id);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private NpgsqlCommand CreateWriteCommand(string commandText, Car car)
    {
        var command = dataSource.CreateCommand(commandText);
        command.Parameters.AddWithValue("p_id", car.Id);
        command.Parameters.AddWithValue("p_make", car.Make);
        command.Parameters.AddWithValue("p_model", car.Model);
        command.Parameters.AddWithValue("p_year", car.Year);
        command.Parameters.AddWithValue("p_type", car.Type);
        command.Parameters.AddWithValue("p_driver", car.Driver);
        command.Parameters.AddWithValue("p_engine", car.Specifications.Engine);
        command.Parameters.AddWithValue("p_horsepower", car.Specifications.Horsepower);
        command.Parameters.AddWithValue("p_top_speed_kmh", car.Specifications.TopSpeedKmh);
        command.Parameters.AddWithValue("p_weight_kg", car.Specifications.WeightKg);
        command.Parameters.AddWithValue("p_features", NpgsqlDbType.Jsonb, JsonSerializer.Serialize(car.Features));
        command.Parameters.AddWithValue("p_is_engine_running", car.IsEngineRunning);
        return command;
    }

    private static Car ReadCar(NpgsqlDataReader reader)
    {
        var featuresJson = reader.GetString(reader.GetOrdinal("features"));
        var features = JsonSerializer.Deserialize<List<string>>(featuresJson) ?? [];
        return new Car(
            reader.GetString(reader.GetOrdinal("id")),
            reader.GetString(reader.GetOrdinal("make")),
            reader.GetString(reader.GetOrdinal("model")),
            reader.GetInt32(reader.GetOrdinal("year")),
            reader.GetString(reader.GetOrdinal("type")),
            reader.GetString(reader.GetOrdinal("driver")),
            new CarSpecifications(
                reader.GetString(reader.GetOrdinal("engine")),
                reader.GetInt32(reader.GetOrdinal("horsepower")),
                reader.GetInt32(reader.GetOrdinal("top_speed_kmh")),
                reader.GetInt32(reader.GetOrdinal("weight_kg"))),
            features,
            reader.GetBoolean(reader.GetOrdinal("is_engine_running")));
    }
}
