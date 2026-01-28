using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Gateway",
        Version = "v1",
        Description = "API Gateway con Service Discovery para gestion de empresas y clientes"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese el token JWT en el formato: Bearer {token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// Configure JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? "MiClaveSecretaSuperSeguraParaJWT2024!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "APIGateway";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "APIServices";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// HttpClient para comunicacion con Discovery y servicios
builder.Services.AddHttpClient();

// Registrar servicio de Discovery con reconexion periodica
builder.Services.AddSingleton<DiscoveryClient>();
builder.Services.AddHostedService<DiscoveryReconnectionService>();

var app = builder.Build();

var discoveryUrl = builder.Configuration["Discovery:Url"] ?? "http://localhost:5003";

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Gateway v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseAuthentication();
app.UseAuthorization();

// Mapear controladores para /api/auth
app.MapControllers();

// Health endpoint
app.MapGet("/health", () => new { status = "healthy", timestamp = DateTime.UtcNow });

// Middleware de routing dinamico con Discovery - EMPRESAS
app.Map("/empresas/{**rest}", async (HttpContext context, IHttpClientFactory httpClientFactory, DiscoveryClient discoveryClient) =>
{
    await ProxyToService(context, httpClientFactory, discoveryClient, "empresas", "api/empresas");
});

// Middleware de routing dinamico con Discovery - CLIENTES
app.Map("/clientes/{**rest}", async (HttpContext context, IHttpClientFactory httpClientFactory, DiscoveryClient discoveryClient) =>
{
    await ProxyToService(context, httpClientFactory, discoveryClient, "clientes", "api/clientes");
});

Console.WriteLine("API Gateway iniciado en puerto 5000 - usando Service Discovery");

app.Run();

// Funcion para hacer proxy al servicio descubierto
static async Task ProxyToService(HttpContext context, IHttpClientFactory httpClientFactory,
    DiscoveryClient discoveryClient, string serviceName, string apiPath)
{
    var httpClient = httpClientFactory.CreateClient();

    // Obtener URL del servicio desde el cliente de Discovery
    var serviceUrl = discoveryClient.GetServiceUrl(serviceName);

    if (string.IsNullOrEmpty(serviceUrl))
    {
        context.Response.StatusCode = 503;
        await context.Response.WriteAsJsonAsync(new
        {
            error = $"Servicio '{serviceName}' no disponible",
            message = "El servicio de discovery no puede encontrar el servicio solicitado. Intente mas tarde."
        });
        return;
    }

    try
    {
        // Construir la URL de destino
        var restPath = context.Request.RouteValues["rest"]?.ToString() ?? "";
        var targetUrl = $"{serviceUrl}/{apiPath}";
        if (!string.IsNullOrEmpty(restPath))
        {
            targetUrl += $"/{restPath}";
        }
        if (context.Request.QueryString.HasValue)
        {
            targetUrl += context.Request.QueryString.Value;
        }

        // Crear la solicitud proxy
        var requestMessage = new HttpRequestMessage
        {
            Method = new HttpMethod(context.Request.Method),
            RequestUri = new Uri(targetUrl)
        };

        // Copiar headers relevantes
        foreach (var header in context.Request.Headers)
        {
            if (!header.Key.Equals("Host", StringComparison.OrdinalIgnoreCase) &&
                !header.Key.Equals("Content-Length", StringComparison.OrdinalIgnoreCase))
            {
                requestMessage.Headers.TryAddWithoutValidation(header.Key, header.Value.ToArray());
            }
        }

        // Copiar el body si existe
        if (context.Request.ContentLength > 0 || context.Request.Headers.ContainsKey("Transfer-Encoding"))
        {
            requestMessage.Content = new StreamContent(context.Request.Body);
            if (context.Request.ContentType != null)
            {
                requestMessage.Content.Headers.ContentType =
                    System.Net.Http.Headers.MediaTypeHeaderValue.Parse(context.Request.ContentType);
            }
        }

        // Enviar la solicitud
        var response = await httpClient.SendAsync(requestMessage);

        // Copiar la respuesta
        context.Response.StatusCode = (int)response.StatusCode;

        foreach (var header in response.Headers)
        {
            context.Response.Headers[header.Key] = header.Value.ToArray();
        }
        foreach (var header in response.Content.Headers)
        {
            context.Response.Headers[header.Key] = header.Value.ToArray();
        }
        context.Response.Headers.Remove("transfer-encoding");

        await response.Content.CopyToAsync(context.Response.Body);
    }
    catch (Exception ex)
    {
        context.Response.StatusCode = 503;
        await context.Response.WriteAsJsonAsync(new
        {
            error = "Error conectando al servicio",
            message = ex.Message
        });
    }
}

public class ServiceInfo
{
    public string ServiceName { get; set; } = string.Empty;
    public string ServiceUrl { get; set; } = string.Empty;
}

// Cliente para Discovery con cache y reintentos
public class DiscoveryClient
{
    private readonly HttpClient _httpClient;
    private readonly string _discoveryUrl;
    private readonly Dictionary<string, (string Url, DateTime CacheTime)> _cache = new();
    private readonly TimeSpan _cacheDuration = TimeSpan.FromSeconds(30);
    private readonly object _lock = new();

    public DiscoveryClient(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClient = httpClientFactory.CreateClient();
        _discoveryUrl = configuration["Discovery:Url"] ?? "http://localhost:5003";
    }

    public string? GetServiceUrl(string serviceName)
    {
        lock (_lock)
        {
            // Verificar cache
            if (_cache.TryGetValue(serviceName, out var cached))
            {
                if (DateTime.UtcNow - cached.CacheTime < _cacheDuration)
                {
                    return cached.Url;
                }
                _cache.Remove(serviceName);
            }
        }

        // Consultar Discovery
        try
        {
            var response = _httpClient.GetAsync($"{_discoveryUrl}/api/discovery/service/{serviceName}").Result;

            if (response.IsSuccessStatusCode)
            {
                var content = response.Content.ReadAsStringAsync().Result;
                using (JsonDocument doc = JsonDocument.Parse(content))
                {
                    var root = doc.RootElement;
                    if (root.TryGetProperty("serviceUrl", out var serviceUrl))
                    {
                        var url = serviceUrl.GetString();
                        if (!string.IsNullOrEmpty(url))
                        {
                            lock (_lock)
                            {
                                _cache[serviceName] = (url, DateTime.UtcNow);
                            }
                            Console.WriteLine($"[Discovery] Servicio encontrado: {serviceName} -> {url}");
                            return url;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Discovery] Error consultando servicio {serviceName}: {ex.Message}");
        }

        return null;
    }

    public void InvalidateCache(string serviceName)
    {
        lock (_lock)
        {
            _cache.Remove(serviceName);
        }
    }

    public void InvalidateAllCache()
    {
        lock (_lock)
        {
            _cache.Clear();
        }
    }
}

// Servicio de reconexion periodica a Discovery
public class DiscoveryReconnectionService : BackgroundService
{
    private readonly DiscoveryClient _discoveryClient;
    private readonly ILogger<DiscoveryReconnectionService> _logger;
    private readonly TimeSpan _reconnectInterval = TimeSpan.FromSeconds(30);

    public DiscoveryReconnectionService(DiscoveryClient discoveryClient, ILogger<DiscoveryReconnectionService> logger)
    {
        _discoveryClient = discoveryClient;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Limpiar cache periodicamente para forzar busquedas nuevas
                _discoveryClient.InvalidateAllCache();
                _logger.LogInformation("Cache de Discovery limpiado - buscando servicios actualizados");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en servicio de reconexion: {ex.Message}");
            }

            await Task.Delay(_reconnectInterval, stoppingToken);
        }
    }
}
