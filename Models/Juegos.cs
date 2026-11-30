
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ProyectoRazor.Models;

public class Juegos
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del videojuego es obligatorio.")]
    [JsonPropertyName("title")]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [JsonPropertyName("short_description")]
    public string Descripcion { get; set; } = "";

    [Required(ErrorMessage = "La imagen es obligatoria.")]
    [Url(ErrorMessage = "Introduce una URL válida para la imagen.")]
    [JsonPropertyName("thumbnail")]
    public string Imagen { get; set; } = "";

    [Required(ErrorMessage = "El género es obligatorio.")]
    [JsonPropertyName("genre")]
    public string Genero { get; set; } = "";

    [Required(ErrorMessage = "La plataforma es obligatoria.")]
    [JsonPropertyName("platform")]
    public string Plataforma { get; set; } = "";

    [Required(ErrorMessage = "La URL del videojuego es obligatoria.")]
    [Url(ErrorMessage = "Introduce una URL válida para el videojuego.")]
    [JsonPropertyName("game_url")]
    public string UrlJuego { get; set; } = "";
}
