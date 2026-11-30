
using Microsoft.EntityFrameworkCore;
using ProyectoRazor.Models;

namespace ProyectoRazor.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Juegos> Juegos { get; set; }
}
