using Microsoft.AspNetCore.Mvc.RazorPages;
using ProyectoRazor.Models;
using ProyectoRazor.Services;

namespace ProyectoRazor.Pages;

public class CatalogoApiModel : PageModel
{
    private readonly JuegoServiceApi _juegoServiceApi;

    public List<JuegoApi> ListaJuegos { get; set; } = new();

    public CatalogoApiModel(JuegoServiceApi juegoServiceApi)
    {
        _juegoServiceApi = juegoServiceApi;
    }

    public async Task OnGetAsync()
    {
        ListaJuegos = await _juegoServiceApi.ObtenerJuegosAsync();
    }
}