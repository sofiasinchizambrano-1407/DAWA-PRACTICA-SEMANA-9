using System.ComponentModel.DataAnnotations;

namespace CategoriasAPI.Models;

public class Categoria
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    public string Nombre { get; set; } = string.Empty;

    public bool Activa { get; set; } = true;
}
