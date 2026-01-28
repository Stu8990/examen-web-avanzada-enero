using Microsoft.AspNetCore.Mvc;
using APIEmpresa.Data;
using APIEmpresa.Models;

namespace APIEmpresa.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmpresasController : ControllerBase
{
    private readonly EmpresaRepository _repository;

    public EmpresasController(EmpresaRepository repository)
    {
        _repository = repository;
    }

    // GET: api/empresas
    [HttpGet]
    public ActionResult<IEnumerable<Empresa>> GetEmpresas()
    {
        return Ok(_repository.GetAll());
    }

    // GET: api/empresas/5
    [HttpGet("{id}")]
    public ActionResult<Empresa> GetEmpresa(int id)
    {
        var empresa = _repository.GetById(id);

        if (empresa == null)
        {
            return NotFound();
        }

        return Ok(empresa);
    }

    // POST: api/empresas
    [HttpPost]
    public ActionResult<Empresa> PostEmpresa(Empresa empresa)
    {
        var created = _repository.Create(empresa);
        return CreatedAtAction(nameof(GetEmpresa), new { id = created.Id }, created);
    }

    // PUT: api/empresas/5
    [HttpPut("{id}")]
    public IActionResult PutEmpresa(int id, Empresa empresa)
    {
        if (id != empresa.Id)
        {
            return BadRequest();
        }

        if (!_repository.Update(empresa))
        {
            return NotFound();
        }

        return NoContent();
    }

    // DELETE: api/empresas/5
    [HttpDelete("{id}")]
    public IActionResult DeleteEmpresa(int id)
    {
        if (!_repository.Delete(id))
        {
            return NotFound();
        }

        return NoContent();
    }
}
