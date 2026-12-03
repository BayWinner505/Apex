using Apex.Catering.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();  // Register controllers with the framework
builder.Services.AddOpenApi();      // Register OpenAPI/Swagger services

// Register database context with the framework
builder.Services.AddDbContext<BookingsDbContext>();
// Add the DbTestInitializer as a scoped service
builder.Services.AddScoped<DbTestDataInitializer>();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.Strict;

});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    AddTestData(app); // Call the helper function to seed the database with test data

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Caterting.Api v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();


// Helper function to run the seeding (Synchronous)
void AddTestData(IHost app)
{
    // We must create a new scope to retrieve scoped services
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        // Get the DbTestDataInitializer service
        var initializer = services.GetRequiredService<DbTestDataInitializer>();
        // Run the initialization logic (Synchronous)
        initializer.Initialize();
    }
}