using APIEmpresa.Models;

namespace APIEmpresa.Data;

public class EmpresaRepository
{
    private readonly List<Empresa> _empresas = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    public EmpresaRepository()
    {
        // Datos iniciales de ejemplo
        _empresas.Add(new Empresa { Id = _nextId++, Nombre = "Tech Solutions S.A.", Ruc = "20123456789", Direccion = "Av. Principal 123" });
        _empresas.Add(new Empresa { Id = _nextId++, Nombre = "Comercial ABC", Ruc = "20987654321", Direccion = "Jr. Comercio 456" });
    }

    public List<Empresa> GetAll()
    {
        lock (_lock)
        {
            return _empresas.ToList();
        }
    }

    public Empresa? GetById(int id)
    {
        lock (_lock)
        {
            return _empresas.FirstOrDefault(e => e.Id == id);
        }
    }

    public Empresa Create(Empresa empresa)
    {
        lock (_lock)
        {
            empresa.Id = _nextId++;
            _empresas.Add(empresa);
            return empresa;
        }
    }

    public bool Update(Empresa empresa)
    {
        lock (_lock)
        {
            var existing = _empresas.FirstOrDefault(e => e.Id == empresa.Id);
            if (existing == null) return false;

            existing.Nombre = empresa.Nombre;
            existing.Ruc = empresa.Ruc;
            existing.Direccion = empresa.Direccion;
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var empresa = _empresas.FirstOrDefault(e => e.Id == id);
            if (empresa == null) return false;

            _empresas.Remove(empresa);
            return true;
        }
    }
}
