
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using ProyectoRazor.Models;
using ProyectoRazor.Data;

namespace ProyectoRazor.Services;

public class JuegoService
{
    private readonly HttpClient _httpClient;
    private readonly AppDbContext _context;

    public JuegoService(HttpClient httpClient, AppDbContext context)
    {
        _httpClient = httpClient;
        _context = context;
    }

    public async Task<List<Juegos>> ObtenerJuegosAsync()
    {
        var respuesta = await _httpClient.GetFromJsonAsync<List<Juegos>>(
            "games?platform=pc"
        );

        return respuesta ?? new List<Juegos>();
    }

    public async Task GuardarJuegosAsync(List<Juegos> juegos)
    {
        var idsExistentes = await _context.Juegos
            .Select(j => j.Id)
            .ToHashSetAsync();

        foreach (var juego in juegos)
        {
            if (!idsExistentes.Contains(juego.Id))
            {
                _context.Juegos.Add(juego);
            }
        }

        await _context.SaveChangesAsync();
    }

    public async Task<List<Juegos>> ObtenerJuegosGuardadosAsync()
    {
        return await _context.Juegos
            .OrderBy(j => j.Nombre)
            .ToListAsync();
    }
}
