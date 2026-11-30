using System.Text.Json.Serialization;

namespace ProyectoRazor.Models;

public class JuegoApi
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = "";

    [JsonPropertyName("genero")]
    public string Genero { get; set; } = "";

    [JsonPropertyName("anio")]
    public int Anio { get; set; }
    
    [JsonPropertyName("imagen")]
    public string Imagen { get; set; } = "";
}