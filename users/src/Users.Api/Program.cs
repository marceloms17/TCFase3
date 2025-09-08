using Users.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add logging configuration using extension method
builder.Host.AddLoggingConfiguration();

// Add DB context configuration using extension method
builder.Services.AddDbContextConfiguration(builder.Configuration);

// Add Identity configuration using extension method
builder.Services.AddIdentityConfiguration();

// Add AutoMapper configuration using extension method
builder.Services.AddAutoMapperConfiguration();

// Register application services using extension method
builder.Services.AddApplicationServices();

// Add monitoring configuration using extension method
builder.Services.AddMonitoringConfiguration();

// Add API Versioning configuration using extension method
builder.Services.AddApiVersioningConfiguration();

// Add JWT Authentication configuration using extension method
builder.Services.AddJwtAuthentication(builder.Configuration);

// Add Controllers configuration using extension method
builder.Services.AddControllersConfiguration();

// Add Swagger configuration using extension method
builder.Services.AddSwaggerConfiguration();

// Add CORS configuration using extension method
builder.Services.AddCorsConfiguration();

// Add Health Checks configuration using extension method
builder.Services.AddHealthChecksConfiguration();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    // Use Swagger configuration using extension method
    app.UseSwaggerConfiguration();
    
    // Apply migrations in development using extension method
    app.ExecuteMigrations();
}

// Use logging configuration using extension method
app.UseLoggingConfiguration();

app.UseRouting();

// Use CORS configuration using extension method
app.UseCorsConfiguration();

// Add application middlewares using extension method
app.UseApplicationMiddlewares();

// Use monitoring middleware
app.UseMonitoringMiddleware();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
// Map health check endpoint using extension method
app.MapHealthChecks();

app.Run();
