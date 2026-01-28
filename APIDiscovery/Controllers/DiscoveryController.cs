using Microsoft.AspNetCore.Mvc;
using APIDiscovery.Models;

namespace APIDiscovery.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DiscoveryController : ControllerBase
{
    private readonly ServiceRegistry _registry;

    public DiscoveryController(ServiceRegistry registry)
    {
        _registry = registry;
    }

    // POST: api/discovery/register
    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest request)
    {
        if (string.IsNullOrEmpty(request.ServiceName) || string.IsNullOrEmpty(request.ServiceUrl))
        {
            return BadRequest("ServiceName y ServiceUrl son requeridos");
        }

        _registry.Register(request.ServiceName, request.ServiceUrl);
        Console.WriteLine($"Servicio registrado: {request.ServiceName} -> {request.ServiceUrl}");

        return Ok(new { message = $"Servicio {request.ServiceName} registrado exitosamente" });
    }

    // DELETE: api/discovery/unregister/{serviceName}
    [HttpDelete("unregister/{serviceName}")]
    public IActionResult Unregister(string serviceName)
    {
        _registry.Unregister(serviceName);
        Console.WriteLine($"Servicio desregistrado: {serviceName}");

        return Ok(new { message = $"Servicio {serviceName} desregistrado" });
    }

    // GET: api/discovery/service/{serviceName}
    [HttpGet("service/{serviceName}")]
    public IActionResult GetService(string serviceName)
    {
        var service = _registry.GetService(serviceName);

        if (service == null)
        {
            return NotFound(new { message = $"Servicio {serviceName} no encontrado" });
        }

        return Ok(service);
    }

    // GET: api/discovery/services
    [HttpGet("services")]
    public IActionResult GetAllServices()
    {
        var services = _registry.GetAllServices();
        return Ok(services);
    }

    // POST: api/discovery/heartbeat/{serviceName}
    [HttpPost("heartbeat/{serviceName}")]
    public IActionResult Heartbeat(string serviceName)
    {
        _registry.Heartbeat(serviceName);
        return Ok(new { message = $"Heartbeat recibido para {serviceName}" });
    }

    // GET: api/discovery/health
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }
}

public class RegisterRequest
{
    public string ServiceName { get; set; } = string.Empty;
    public string ServiceUrl { get; set; } = string.Empty;
}
