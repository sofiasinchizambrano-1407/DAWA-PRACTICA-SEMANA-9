using CategoriasAPI.Models;

namespace CategoriasAPI.Services;

public class CategoriaService
{
    private readonly object _lock = new();
    private readonly List<Categoria> _categorias = new()
    {
        new() { Id = 1, Nombre = "Computadoras", Activa = true },
        new() { Id = 2, Nombre = "Accesorios", Activa = true },
        new() { Id = 3, Nombre = "Componentes electrónicos", Activa = false }
    };
    private int _siguienteId = 4;

    private static Categoria Copiar(Categoria c) => new()
    { Id = c.Id, Nombre = c.Nombre, Activa = c.Activa };

    public List<Categoria> ObtenerTodas()
    {
        lock (_lock) return _categorias.Select(Copiar).ToList();
    }

    public Categoria? ObtenerPorId(int id)
    {
        lock (_lock)
        {
            var c = _categorias.Find(x => x.Id == id);
            return c is null ? null : Copiar(c);
        }
    }

    public Categoria Agregar(Categoria categoria)
    {
        lock (_lock)
        {
            var nueva = new Categoria { Id = _siguienteId++, Nombre = categoria.Nombre.Trim(), Activa = categoria.Activa };
            _categorias.Add(nueva);
            return Copiar(nueva);
        }
    }

    public Categoria? Actualizar(int id, Categoria categoria)
    {
        lock (_lock)
        {
            var existente = _categorias.Find(c => c.Id == id);
            if (existente is null) return null;
            existente.Nombre = categoria.Nombre.Trim();
            existente.Activa = categoria.Activa;
            return Copiar(existente);
        }
    }

    public bool Eliminar(int id)
    {
        lock (_lock) return _categorias.RemoveAll(c => c.Id == id) > 0;
    }
}
