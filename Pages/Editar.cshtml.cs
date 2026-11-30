
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoRazor.Data;
using ProyectoRazor.Models;

namespace ProyectoRazor.Pages;

public class EditarModel : PageModel
{
    private readonly AppDbContext _context;

    public EditarModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Juegos Juego { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var juego = await _context.Juegos.FindAsync(id);

        if (juego == null)
        {
            return NotFound();
        }

        Juego = juego;

        return Page();
    }

    
public async Task<IActionResult> OnPostAsync()
{
    if (!ModelState.IsValid)
    {
        return Page();
    }

    var juegoExistente = await _context.Juegos.FindAsync(Juego.Id);

    if (juegoExistente == null)
        {
        return NotFound();
            }

        juegoExistente.Nombre = Juego.Nombre;
        juegoExistente.Descripcion = Juego.Descripcion;
        juegoExistente.Genero = Juego.Genero;
        juegoExistente.Plataforma = Juego.Plataforma;
        juegoExistente.Imagen = Juego.Imagen;
        juegoExistente.UrlJuego = Juego.UrlJuego;

        await _context.SaveChangesAsync();

        return RedirectToPage("/Editar", new { id = Juego.Id });
    }

}
