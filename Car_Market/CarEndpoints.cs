using CarMarket.Application.Cars;

namespace CarMarket.Api;

public static class CarEndpoints
{
    public static IEndpointRouteBuilder MapCarEndpoints(this IEndpointRouteBuilder app)
    {
        var cars = app.MapGroup("/api/cars").WithTags("Cars");

        cars.MapGet("/", async (ICarService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.GetAllAsync(cancellationToken)))
            .WithName("GetCars");

        cars.MapGet("/{id}", async (string id, ICarService service, CancellationToken cancellationToken) =>
        {
            var car = await service.GetByIdAsync(id, cancellationToken);
            return car is null ? Results.NotFound() : Results.Ok(car);
        }).WithName("GetCarById");

        cars.MapPost("/", async (CarRequest request, ICarService service, CancellationToken cancellationToken) =>
        {
            try
            {
                var car = await service.CreateAsync(request, cancellationToken);
                return Results.Created($"/api/cars/{car.Id}", car);
            }
            catch (ArgumentException exception)
            {
                return Results.BadRequest(new { error = exception.Message });
            }
        }).WithName("CreateCar");

        cars.MapPut("/{id}", async (string id, CarRequest request, ICarService service, CancellationToken cancellationToken) =>
        {
            try
            {
                var car = await service.UpdateAsync(id, request, cancellationToken);
                return car is null ? Results.NotFound() : Results.Ok(car);
            }
            catch (ArgumentException exception)
            {
                return Results.BadRequest(new { error = exception.Message });
            }
        }).WithName("UpdateCar");

        cars.MapDelete("/{id}", async (string id, ICarService service, CancellationToken cancellationToken) =>
            await service.DeleteAsync(id, cancellationToken) ? Results.NoContent() : Results.NotFound())
            .WithName("DeleteCar");

        return app;
    }
}
