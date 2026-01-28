using Microsoft.AspNetCore.Mvc;
using APICliente.Data;
using APICliente.Models;

namespace APICliente.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly ClienteRepository _repository;

    public ClientesController(ClienteRepository repository)
    {
        _repository = repository;
    }

    // GET: api/clientes
    [HttpGet]
    public ActionResult<IEnumerable<Cliente>> GetClientes()
    {
        return Ok(_repository.GetAll());
    }

    // GET: api/clientes/5
    [HttpGet("{id}")]
    public ActionResult<Cliente> GetCliente(int id)
    {
        var cliente = _repository.GetById(id);

        if (cliente == null)
        {
            return NotFound();
        }

        return Ok(cliente);
    }

    // POST: api/clientes
    [HttpPost]
    public ActionResult<Cliente> PostCliente(Cliente cliente)
    {
        var created = _repository.Create(cliente);
        return CreatedAtAction(nameof(GetCliente), new { id = created.Id }, created);
    }

    // PUT: api/clientes/5
    [HttpPut("{id}")]
    public IActionResult PutCliente(int id, Cliente cliente)
    {
        if (id != cliente.Id)
        {
            return BadRequest();
        }

        if (!_repository.Update(cliente))
        {
            return NotFound();
        }

        return NoContent();
    }

    // DELETE: api/clientes/5
    [HttpDelete("{id}")]
    public IActionResult DeleteCliente(int id)
    {
        if (!_repository.Delete(id))
        {
            return NotFound();
        }

        return NoContent();
    }
}
