
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProyectoRazor.Models;
using ProyectoRazor.Services;

namespace ProyectoRazor.Pages;

public class CatalogoModel : PageModel
{
    private readonly JuegoService _juegoService;

    public List<Juegos> ListaJuegos { get; set; } = new();

    public List<string> Generos { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string Busqueda { get; set; } = "";

    [BindProperty(SupportsGet = true)]
    public string GeneroSeleccionado { get; set; } = "Todos";

    public CatalogoModel(JuegoService juegoService)
    {
        _juegoService = juegoService;
    }

    public async Task OnGetAsync()
    {
        // Consultar los videojuegos de FreeToGame.
        var juegosApi = await _juegoService.ObtenerJuegosAsync();

        // Guardar solamente los videojuegos nuevos.
        await _juegoService.GuardarJuegosAsync(juegosApi);

        // Obtener los videojuegos desde SQLite.
        ListaJuegos = await _juegoService.ObtenerJuegosGuardadosAsync();

        // Preparar los géneros para el filtro.
        Generos = ListaJuegos
            .Select(j => j.Genero)
            .Where(g => !string.IsNullOrWhiteSpace(g))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g)
            .ToList();
    }
}
