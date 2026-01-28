using APIDiscovery.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registrar el Service Registry como Singleton
builder.Services.AddSingleton<ServiceRegistry>();

// Servicio de limpieza de servicios inactivos
builder.Services.AddHostedService<CleanupService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

Console.WriteLine("Discovery Service iniciado en puerto 5003");

app.Run();

// Servicio de limpieza en background
public class CleanupService : BackgroundService
{
    private readonly ServiceRegistry _registry;
    private readonly TimeSpan _cleanupInterval = TimeSpan.FromSeconds(30);
    private readonly TimeSpan _staleTimeout = TimeSpan.FromMinutes(2);

    public CleanupService(ServiceRegistry registry)
    {
        _registry = registry;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(_cleanupInterval, stoppingToken);
            _registry.CleanupStaleServices(_staleTimeout);
        }
    }
}
