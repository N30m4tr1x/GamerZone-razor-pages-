
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProyectoRazor.Services;

namespace ProyectoRazor.Pages;

public class IndexModel : PageModel
{
    private readonly JuegoService _juegoService;
    private readonly JuegoServiceApi _juegoServiceApi;

    public string MensajeBienvenida { get; set; } = "";

    public int CantidadFreeToGame { get; set; }
    public int CantidadWebApi { get; set; }
    public int TotalJuegos => CantidadFreeToGame + CantidadWebApi;

    public bool FreeToGameDisponible { get; set; }
    public bool WebApiDisponible { get; set; }

    public IndexModel(
        JuegoService juegoService,
        JuegoServiceApi juegoServiceApi)
    {
        _juegoService = juegoService;
        _juegoServiceApi = juegoServiceApi;
    }

    public async Task OnGetAsync()
    {
        MensajeBienvenida =
            "Descubre nuevos mundos, explora grandes aventuras y encuentra tus videojuegos favoritos en un solo lugar.";

        try
        {
            var juegosFreeToGame =
                await _juegoService.ObtenerJuegosAsync();

            CantidadFreeToGame = juegosFreeToGame.Count;
            FreeToGameDisponible = true;
        }
        catch
        {
            FreeToGameDisponible = false;
        }

        try
        {
            var juegosWebApi =
                await _juegoServiceApi.ObtenerJuegosAsync();

            CantidadWebApi = juegosWebApi.Count;
            WebApiDisponible = true;
        }
        catch
        {
            WebApiDisponible = false;
        }
    }
}
