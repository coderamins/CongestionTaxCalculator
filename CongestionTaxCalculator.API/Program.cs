using CongestionTaxCalculator.Application;
using CongestionTaxCalculator.Application.DTOs;
using CongestionTaxCalculator.Application.Interfaces;
using CongestionTaxCalculator.Infrastructure;
using CongestionTaxCalculator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddAppication();

builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SQLiteContext>();
    context.Database.Migrate();
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();


#region Endpoints
// Registers a vehicle passage and optionally calculates congestion tax.
// Endpoint: POST /api/tax
app.MapPost("/api/tax", async (
    RegisterVehiclePassDto request,
    SQLiteContext context,
    ICongestionTaxCalculator calculator,
    IVehicleService vehicleService,
    IVehiclePassService passService) =>
{
    // Try to find an existing vehicle by registration number
    var vehicle =await vehicleService.GetVehicle(request.RegistrationNumber);

    // If the vehicle does not exist, create it with the provided type or default to "Car"
    if (vehicle == null)
    {
        var defaultType = request.VehicleType ?? "Car";
        vehicle = await vehicleService.CreateVehicle(request.RegistrationNumber, defaultType);
    }

    // Assign the vehicle ID to the incoming DTO before creating the pass record
    //==== When project goes be bigger we can use from CQRS in Application layer ====
    request.VehicleId = vehicle.Id;

    // Register the vehicle passage (records the event in the database)
    var record =await passService.RegisterVehiclePass(request);

    // If AutoCalculate flag is true, calculate the congestion tax immediately
    if (request.AutoCalculate)
    {
        var tax =await calculator.GetTax(vehicle);
        return Results.Ok(new { Message = "Pass recorded", Tax = tax });
    }

    return Results.Created($"/api/passes/{record.Id}", record);
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.MapGet("/api/vehicles/{vehicleId}/tax", async (
//    int vehicleId,
//    DateTime date,
//    SQLiteContext context,
//    ICongestionTaxCalculator calculator) =>
//{
//    var vehicle = await context.Vehicles.FindAsync(vehicleId);
//    if (vehicle == null)
//        return Results.NotFound("Vehicle not found");

//    var tax = calculator.GetTax(vehicle, date);
//    return Results.Ok(new { Vehicle = vehicle.RegistrationNumber, Date = date.Date, Tax = tax });
//});
#endregion


app.Run();
