
using Microsoft.EntityFrameworkCore;
using ProyectoRazor.Data;
using ProyectoRazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Servicios de Razor Pages.
builder.Services.AddRazorPages();

// Conexión con FreeToGame.
builder.Services.AddHttpClient<JuegoService>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["ApiSettings:FreeToGameUrl"]!
    );
});

// Conexión con la base de datos SQLite.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);
builder.Services.AddHttpClient<JuegoServiceApi>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["ApiSettings:WebApiUrl"]!
    );
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
