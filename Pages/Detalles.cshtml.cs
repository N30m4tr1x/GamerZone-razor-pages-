
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoRazor.Data;
using ProyectoRazor.Models;

namespace ProyectoRazor.Pages;

public class DetallesModel : PageModel
{
    private readonly AppDbContext _context;

    public Juegos Juego { get; set; } = new();

    public DetallesModel(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var juego = await _context.Juegos
            .FirstOrDefaultAsync(j => j.Id == id);

        if (juego == null)
        {
            return NotFound();
        }

        Juego = juego;

        return Page();
    }
}
