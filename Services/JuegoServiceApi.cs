using System.Net.Http.Json;
using ProyectoRazor.Models;

namespace ProyectoRazor.Services;

public class JuegoServiceApi
{
    private readonly HttpClient _httpClient;

    public JuegoServiceApi(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<JuegoApi>> ObtenerJuegosAsync()
    {
        var juegos = await _httpClient.GetFromJsonAsync<List<JuegoApi>>(
            "api/Juegos"
        );

        return juegos ?? new List<JuegoApi>();
    }
}