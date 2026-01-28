using APICliente.Models;

namespace APICliente.Data;

public class ClienteRepository
{
    private readonly List<Cliente> _clientes = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    public ClienteRepository()
    {
        // Datos iniciales de ejemplo
        _clientes.Add(new Cliente { Id = _nextId++, Nombre = "Juan", Apellido = "Perez", Numero = "999111222" });
        _clientes.Add(new Cliente { Id = _nextId++, Nombre = "Maria", Apellido = "Lopez", Numero = "999333444" });
    }

    public List<Cliente> GetAll()
    {
        lock (_lock)
        {
            return _clientes.ToList();
        }
    }

    public Cliente? GetById(int id)
    {
        lock (_lock)
        {
            return _clientes.FirstOrDefault(c => c.Id == id);
        }
    }

    public Cliente Create(Cliente cliente)
    {
        lock (_lock)
        {
            cliente.Id = _nextId++;
            _clientes.Add(cliente);
            return cliente;
        }
    }

    public bool Update(Cliente cliente)
    {
        lock (_lock)
        {
            var existing = _clientes.FirstOrDefault(c => c.Id == cliente.Id);
            if (existing == null) return false;

            existing.Nombre = cliente.Nombre;
            existing.Apellido = cliente.Apellido;
            existing.Numero = cliente.Numero;
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var cliente = _clientes.FirstOrDefault(c => c.Id == id);
            if (cliente == null) return false;

            _clientes.Remove(cliente);
            return true;
        }
    }
}
