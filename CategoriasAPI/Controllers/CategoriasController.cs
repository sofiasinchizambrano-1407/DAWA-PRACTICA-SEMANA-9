using Microsoft.AspNetCore.Mvc;
using CategoriasAPI.Models;
using CategoriasAPI.Services;

namespace CategoriasAPI.Controllers;

[ApiController]
[Route("api/categorias")]
public class CategoriasController : ControllerBase
{
    private readonly CategoriaService _service;
    public CategoriasController(CategoriaService service) => _service = service;

    [HttpGet]
    public IActionResult ObtenerTodas() => Ok(_service.ObtenerTodas());

    [HttpGet("{id:int}")]
    public IActionResult ObtenerPorId(int id)
    {
        var categoria = _service.ObtenerPorId(id);
        if (categoria is null) return NotFound(new { mensaje = "Categoría no encontrada." });
        return Ok(categoria);
    }

    [HttpPost]
    public IActionResult Crear([FromBody] Categoria categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria.Nombre))
            return BadRequest(new { mensaje = "El nombre es obligatorio." });
        var nueva = _service.Agregar(categoria);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = nueva.Id }, nueva);
    }

    [HttpPut("{id:int}")]
    public IActionResult Actualizar(int id, [FromBody] Categoria categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria.Nombre))
            return BadRequest(new { mensaje = "El nombre es obligatorio." });
        var actualizada = _service.Actualizar(id, categoria);
        if (actualizada is null) return NotFound(new { mensaje = "Categoría no encontrada." });
        return Ok(new { mensaje = "Categoría actualizada correctamente.", categoria = actualizada });
    }

    [HttpDelete("{id:int}")]
    public IActionResult Eliminar(int id)
    {
        if (!_service.Eliminar(id)) return NotFound(new { mensaje = "Categoría no encontrada." });
        return NoContent();
    }
}
