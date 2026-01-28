using APICliente.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registrar repositorio en memoria como Singleton
builder.Services.AddSingleton<ClienteRepository>();

// Servicio de registro en Discovery
builder.Services.AddSingleton<DiscoveryRegistrationService>();
builder.Services.AddHostedService<DiscoveryRegistrationService>(sp => sp.GetRequiredService<DiscoveryRegistrationService>());

var discoveryUrl = builder.Configuration["Discovery:Url"] ?? "http://localhost:5003";
var serviceUrl = builder.Configuration["Service:Url"] ?? "http://localhost:8087";
var serviceName = "clientes";

var app = builder.Build();

// Iniciar servicio de registro
var registrationService = app.Services.GetRequiredService<DiscoveryRegistrationService>();
registrationService.Initialize(discoveryUrl, serviceName, serviceUrl);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Health endpoint
app.MapGet("/health", () => new { status = "healthy", timestamp = DateTime.UtcNow });

app.MapControllers();

Console.WriteLine($"APICliente iniciado en {serviceUrl} - intentando registrarse en Discovery");

app.Run();

// Servicio para registro y reintentos periodicos
public class DiscoveryRegistrationService : BackgroundService
{
    private string? _discoveryUrl;
    private string? _serviceName;
    private string? _serviceUrl;
    private readonly HttpClient _httpClient;
    private bool _registered = false;
    private readonly TimeSpan _retryInterval = TimeSpan.FromSeconds(15);

    public DiscoveryRegistrationService()
    {
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
    }

    public void Initialize(string discoveryUrl, string serviceName, string serviceUrl)
    {
        _discoveryUrl = discoveryUrl;
        _serviceName = serviceName;
        _serviceUrl = serviceUrl;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (!_registered && _discoveryUrl != null && _serviceName != null && _serviceUrl != null)
                {
                    var response = await _httpClient.PostAsJsonAsync($"{_discoveryUrl}/api/discovery/register", new
                    {
                        ServiceName = _serviceName,
                        ServiceUrl = _serviceUrl
                    }, stoppingToken);

                    if (response.IsSuccessStatusCode)
                    {
                        _registered = true;
                        Console.WriteLine($"Registrado en Discovery: {_serviceName} -> {_serviceUrl}");
                    }
                    else
                    {
                        Console.WriteLine($"Fallo al registrarse en Discovery (status: {response.StatusCode})");
                    }
                }
                else if (_registered && _discoveryUrl != null && _serviceName != null)
                {
                    try
                    {
                        var response = await _httpClient.PostAsync($"{_discoveryUrl}/api/discovery/heartbeat/{_serviceName}", null, stoppingToken);
                        if (!response.IsSuccessStatusCode)
                        {
                            Console.WriteLine($"Heartbeat fallido - intentando re-registrarse");
                            _registered = false;
                        }
                    }
                    catch
                    {
                        _registered = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en registro Discovery: {ex.Message}");
                _registered = false;
            }

            await Task.Delay(_retryInterval, stoppingToken);
        }
    }
}
