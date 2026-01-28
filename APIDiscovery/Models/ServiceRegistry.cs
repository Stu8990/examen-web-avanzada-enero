namespace APIDiscovery.Models;

public class ServiceRegistration
{
    public string ServiceName { get; set; } = string.Empty;
    public string ServiceUrl { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public DateTime LastHeartbeat { get; set; } = DateTime.UtcNow;
}

public class ServiceRegistry
{
    private readonly Dictionary<string, ServiceRegistration> _services = new();
    private readonly object _lock = new();

    public void Register(string serviceName, string serviceUrl)
    {
        lock (_lock)
        {
            _services[serviceName] = new ServiceRegistration
            {
                ServiceName = serviceName,
                ServiceUrl = serviceUrl,
                RegisteredAt = DateTime.UtcNow,
                LastHeartbeat = DateTime.UtcNow
            };
        }
    }

    public void Unregister(string serviceName)
    {
        lock (_lock)
        {
            _services.Remove(serviceName);
        }
    }

    public ServiceRegistration? GetService(string serviceName)
    {
        lock (_lock)
        {
            return _services.TryGetValue(serviceName, out var service) ? service : null;
        }
    }

    public IReadOnlyList<ServiceRegistration> GetAllServices()
    {
        lock (_lock)
        {
            return _services.Values.ToList();
        }
    }

    public void Heartbeat(string serviceName)
    {
        lock (_lock)
        {
            if (_services.TryGetValue(serviceName, out var service))
            {
                service.LastHeartbeat = DateTime.UtcNow;
            }
        }
    }

    public void CleanupStaleServices(TimeSpan timeout)
    {
        lock (_lock)
        {
            var staleServices = _services
                .Where(kvp => DateTime.UtcNow - kvp.Value.LastHeartbeat > timeout)
                .Select(kvp => kvp.Key)
                .ToList();

            foreach (var serviceName in staleServices)
            {
                _services.Remove(serviceName);
                Console.WriteLine($"Servicio eliminado por timeout: {serviceName}");
            }
        }
    }
}
